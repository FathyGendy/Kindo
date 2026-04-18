using Kindo.Models;
using Kindo.Repositories;
using Kindo.ViewModels;

namespace Kindo.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;

        public CommentService(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<CommentViewModel> AddCommentAsync(int kindoId, string userId, string text)
        {
            var comment = new Comment
            {
                KindoActId = kindoId,
                UserId = userId,
                Text = text,
                CreatedAt = DateTime.UtcNow
            };

            await _commentRepository.CreateAsync(comment);

            return new CommentViewModel
            {
                Id = comment.Id,
                AuthorId = userId,
                Text = text,
                CreatedAt = comment.CreatedAt
            };
        }

        public async Task<List<CommentViewModel>> GetCommentsAsync(int kindoId, int page, int pageSize)
        {
            var comments = await _commentRepository.GetByKindoIdAsync(kindoId, page, pageSize);
            
            return comments.Select(c => new CommentViewModel
            {
                Id = c.Id,
                AuthorId = c.UserId,
                AuthorName = c.User?.DisplayName ?? "Unknown",
                AuthorAvatarUrl = c.User?.AvatarUrl,
                Text = c.Text,
                CreatedAt = c.CreatedAt
            }).ToList();
        }
    }
}
