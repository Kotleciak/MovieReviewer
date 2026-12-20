using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MovieReviewer.UnitTests.Controllers
{
    public class CommentControllerUnitTests
    {
        [Fact]
        public async Task GetComments_WhenEverythingIsOk_ShouldReturnAllComments()
        {
            throw new NotImplementedException();
        }
        [Fact]
        public async Task GetComments_WhenMovieMovieIsNotInDatabase_ShouldReturnEmptyList()
        {
            throw new NotImplementedException();
        }
        [Fact]
        public async Task GetComments_WhenMovieDoesNotExists_ShouldRedirectToNotFound()
        {
            throw new NotImplementedException();
        }
        [Fact]
        public async Task DeleteComment_WhenEverythingIsOk_ShouldDeleteThisComment()
        {
            throw new NotImplementedException();
        }
        [Fact]
        public async Task DeleteComment_WhenUserIsNotAuthenticated_ShouldReturnUnauthorized()
        {
            throw new NotImplementedException();
        }
        [Fact]
        public async Task DeleteComment_WhenCommentDoesNotBelongToUser_ShouldReturnUnauthorized()
        {
            throw new NotImplementedException();
        }
        [Fact]
        public async Task CreateComment_WhenEverythingIsOk_ShouldCreateNewComment()
        {
            throw new NotImplementedException();
        }
        [Fact]
        public async Task CreateComment_WhenUserIsNotAuthenticated_ShouldReturnUnauthorized()
        {
            throw new NotImplementedException();
        }
        [Fact]
        public async Task CreateComment_WhenTextIsEmptyOrNull_ShouldReturnBadRequest()
        {
            throw new NotImplementedException();
        }
    }
}
