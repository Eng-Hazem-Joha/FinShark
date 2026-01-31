using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly AppDbContext _appDbContext;
        public CommentRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<Comment> CreateCommentAsync(Comment commentModel)
        {
            await _appDbContext.Comments.AddAsync(commentModel);
            await _appDbContext.SaveChangesAsync();
            return commentModel;

        }

        public async Task<Comment?> DeleteCommentAsync(int id)
        {
            var commentModel = await _appDbContext.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (commentModel == null)
            {
                return null;
            }
            _appDbContext.Comments.Remove(commentModel);
            await _appDbContext.SaveChangesAsync();
            return commentModel;
        }

        public async Task<List<Comment>> GetAllCommentsAsync()
        {
            return await _appDbContext.Comments.ToListAsync();
        }

        public async Task<Comment?> GetCommentAsyncById(int id)
        {
            return await _appDbContext.Comments.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Comment?> UpdateCommentAsync(int id, Comment comment)
        {
            var existingComment = await _appDbContext.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (existingComment == null)
            {
                return null;
            }
            existingComment.Title = comment.Title;
            existingComment.Content = comment.Content;
            await _appDbContext.SaveChangesAsync();
            return existingComment;
        }
    }
}