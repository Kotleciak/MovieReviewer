using System.ComponentModel.DataAnnotations;
using System.Buffers.Binary;
using Microsoft.AspNetCore.Http;

namespace MovieReviewer.Utility
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class ImageDimensionsAttribute : ValidationAttribute
    {
        private readonly int _maxWidth;
        private readonly int _maxHeight;

        public ImageDimensionsAttribute(int maxWidth, int maxHeight)
        {
            _maxWidth = maxWidth;
            _maxHeight = maxHeight;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
            {
                return ValidationResult.Success;
            }

            if (value is not IFormFile file || file.Length == 0)
            {
                return new ValidationResult(ErrorMessage ?? "The uploaded file must be a supported image.");
            }

            try
            {
                using var stream = file.OpenReadStream();
                var dimensions = ReadDimensions(stream);
                if (dimensions is not null && dimensions.Value.Width > 0 && dimensions.Value.Height > 0 && dimensions.Value.Width <= _maxWidth && dimensions.Value.Height <= _maxHeight)
                {
                    return ValidationResult.Success;
                }
            }
            catch (IOException)
            {
            }
            catch (ArgumentException)
            {
            }

            return new ValidationResult(ErrorMessage ?? $"The image must not exceed {_maxWidth}x{_maxHeight} pixels.");
        }

        private static (int Width, int Height)? ReadDimensions(Stream stream)
        {
            Span<byte> signature = stackalloc byte[2];
            if (!TryReadExactly(stream, signature))
            {
                return null;
            }

            if (signature.SequenceEqual(new byte[] { 0xff, 0xd8 }))
            {
                return ReadJpegDimensions(stream);
            }

            Span<byte> remainingSignature = stackalloc byte[6];
            if (!TryReadExactly(stream, remainingSignature))
            {
                return null;
            }

            if (signature[0] == 137 && signature[1] == 80 && remainingSignature.SequenceEqual(new byte[] { 78, 71, 13, 10, 26, 10 }))
            {
                Span<byte> dimensions = stackalloc byte[16];
                if (!TryReadExactly(stream, dimensions))
                {
                    return null;
                }

                return (BinaryPrimitives.ReadInt32BigEndian(dimensions[8..12]), BinaryPrimitives.ReadInt32BigEndian(dimensions[12..16]));
            }

            if (signature.SequenceEqual("GI"u8) && (remainingSignature[..4].SequenceEqual("F87a"u8) || remainingSignature[..4].SequenceEqual("F89a"u8)))
            {
                Span<byte> heightBytes = stackalloc byte[2];
                if (!TryReadExactly(stream, heightBytes))
                {
                    return null;
                }

                return (BinaryPrimitives.ReadUInt16LittleEndian(remainingSignature[4..6]), BinaryPrimitives.ReadUInt16LittleEndian(heightBytes));
            }

            if (signature.SequenceEqual("BM"u8))
            {
                Span<byte> header = stackalloc byte[16];
                Span<byte> dimensions = stackalloc byte[8];
                if (!TryReadExactly(stream, header) || !TryReadExactly(stream, dimensions))
                {
                    return null;
                }

                var width = Math.Abs((long)BinaryPrimitives.ReadInt32LittleEndian(dimensions[..4]));
                var height = Math.Abs((long)BinaryPrimitives.ReadInt32LittleEndian(dimensions[4..]));
                return width <= int.MaxValue && height <= int.MaxValue ? ((int)width, (int)height) : null;
            }

            if (signature.SequenceEqual("RI"u8) && remainingSignature[..2].SequenceEqual("FF"u8))
            {
                Span<byte> webpSignature = stackalloc byte[4];
                if (!TryReadExactly(stream, webpSignature) || !webpSignature.SequenceEqual("WEBP"u8))
                {
                    return null;
                }

                return ReadWebpDimensions(stream);
            }

            return null;
        }

        private static (int Width, int Height)? ReadWebpDimensions(Stream stream)
        {
            Span<byte> chunk = stackalloc byte[8];
            while (TryReadExactly(stream, chunk))
            {
                var size = BinaryPrimitives.ReadUInt32LittleEndian(chunk[4..]);
                if (chunk[..4].SequenceEqual("VP8X"u8))
                {
                    Span<byte> data = stackalloc byte[10];
                    if (!TryReadExactly(stream, data))
                    {
                        return null;
                    }

                    var width = 1 + data[4] + (data[5] << 8) + (data[6] << 16);
                    var height = 1 + data[7] + (data[8] << 8) + (data[9] << 16);
                    return (width, height);
                }

                if (chunk[..4].SequenceEqual("VP8L"u8))
                {
                    Span<byte> data = stackalloc byte[5];
                    if (!TryReadExactly(stream, data) || data[0] != 0x2f)
                    {
                        return null;
                    }

                    var width = 1 + data[1] + ((data[2] & 0x3f) << 8);
                    var height = 1 + (data[2] >> 6) + (data[3] << 2) + ((data[4] & 0x0f) << 10);
                    return (width, height);
                }

                if (chunk[..4].SequenceEqual("VP8 "u8))
                {
                    Span<byte> data = stackalloc byte[10];
                    if (!TryReadExactly(stream, data) || data[3] != 0x9d || data[4] != 0x01 || data[5] != 0x2a)
                    {
                        return null;
                    }

                    var width = BinaryPrimitives.ReadUInt16LittleEndian(data[6..8]) & 0x3fff;
                    var height = BinaryPrimitives.ReadUInt16LittleEndian(data[8..10]) & 0x3fff;
                    return (width, height);
                }

                var remaining = (long)size + (size & 1);
                if (stream.CanSeek)
                {
                    stream.Seek(remaining, SeekOrigin.Current);
                }
                else
                {
                    Span<byte> buffer = stackalloc byte[256];
                    while (remaining > 0)
                    {
                        var read = stream.Read(buffer[..(int)Math.Min(buffer.Length, remaining)]);
                        if (read == 0)
                        {
                            return null;
                        }

                        remaining -= read;
                    }
                }
            }

            return null;
        }

        private static (int Width, int Height)? ReadJpegDimensions(Stream stream)
        {
            while (true)
            {
                int markerPrefix;
                do
                {
                    markerPrefix = stream.ReadByte();
                    if (markerPrefix < 0)
                    {
                        return null;
                    }
                } while (markerPrefix != 0xff);

                int marker;
                do
                {
                    marker = stream.ReadByte();
                    if (marker < 0)
                    {
                        return null;
                    }
                } while (marker == 0xff);

                if (marker == 0xd9 || marker == 0xda)
                {
                    return null;
                }

                if (marker == 0x01 || marker is >= 0xd0 and <= 0xd7)
                {
                    continue;
                }

                Span<byte> segmentLengthBytes = stackalloc byte[2];
                if (!TryReadExactly(stream, segmentLengthBytes))
                {
                    return null;
                }

                var segmentLength = BinaryPrimitives.ReadUInt16BigEndian(segmentLengthBytes);
                if (segmentLength < 2)
                {
                    return null;
                }

                if (marker is 0xc0 or 0xc1 or 0xc2 or 0xc3 or 0xc5 or 0xc6 or 0xc7 or 0xc9 or 0xca or 0xcb or 0xcd or 0xce or 0xcf)
                {
                    Span<byte> frame = stackalloc byte[5];
                    if (!TryReadExactly(stream, frame))
                    {
                        return null;
                    }

                    return (BinaryPrimitives.ReadUInt16BigEndian(frame[3..5]), BinaryPrimitives.ReadUInt16BigEndian(frame[1..3]));
                }

                if (stream.CanSeek)
                {
                    stream.Seek(segmentLength - 2, SeekOrigin.Current);
                }
                else
                {
                    Span<byte> buffer = stackalloc byte[256];
                    var remaining = segmentLength - 2;
                    while (remaining > 0)
                    {
                        var read = stream.Read(buffer[..Math.Min(buffer.Length, remaining)]);
                        if (read == 0)
                        {
                            return null;
                        }

                        remaining -= read;
                    }
                }
            }
        }

        private static bool TryReadExactly(Stream stream, Span<byte> buffer)
        {
            var read = 0;
            while (read < buffer.Length)
            {
                var count = stream.Read(buffer[read..]);
                if (count == 0)
                {
                    return false;
                }

                read += count;
            }

            return true;
        }
    }
}
