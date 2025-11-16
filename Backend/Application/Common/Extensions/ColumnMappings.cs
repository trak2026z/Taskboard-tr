using Application.Dto.Column;
using Domain.Entities;

namespace Application.Common.Extensions
{
    public static class ColumnMappings
    {
        public static ColumnDto ToDto(this Column column)
        => new()
        {
            Id = column.Id,
            Name = column.Name,
            Position = column.Position
        };
    }
}
