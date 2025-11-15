using Application.Dto.Board;
using Application.Dto.User;
using Domain.Entities;

namespace Application.Common.Extensions
{
    public static class BoardMappings
    {
        public static BoardDto ToDto(this Board board)
        => new()
        {
            Id = board.Id,
            Title = board.Title,
            Description = board.Description ?? "",
            Owner = new UserDto
            {
                Id = board.Owner.Id,
                Username = board.Owner.Username,
                Email = board.Owner.Email
            },
            Members = board.Members.Select(m => new UserDto
            {
                Id = m.Id,
                Username = m.Username,
                Email = m.Email
            }).ToList()
        };
    }
}
