using Mapster;
using Multitool.Domain.Entities.Shared;
using Multitool.Domain.Entities.Calendar;
using Multitool.Domain.Entities.Identity;
using Multitool.Domain.Entities.Kanban;
using Multitool.Domain.Entities.Todo;
using Multitool.Domain.Entities.Table;
using Multitool.Application.Models.Todo;
using Multitool.Application.Models.Table;
using Multitool.Application.Models.Calendar;
using Multitool.Application.Models.Kanban;
using Multitool.Application.Models.Identity;
using Multitool.Application.Models.Shared;

namespace Multitool.Application.Mappings;

public class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CalendarEvent, EventSearchResponseModel>()
            .Map(dest => dest.EventId, src => src.Id)
            .Map(dest => dest.EventTitle, src => src.Title)
            .Map(dest => dest.EventNote, src => src.Note);

        config.NewConfig<CalendarEvent, CalendarEventModel>()
            .Map(dest => dest.Id, src => src.Id.ToString())
            .Map(dest => dest.IsTodo, src => false);

        // -----------------------------------------------------------------

        config.NewConfig<CreateTodoRequest, Todo>()
            .Map(dest => dest.IsDone, src => false)
            .Map(dest => dest.CreationDateTime, src => DateTime.Now);

        // -----------------------------------------------------------------

        config.NewConfig<CreateBoardRequest, Board>()
            .Map(dest => dest.CreatedAt, src => DateTime.Now);

        config.NewConfig<Board, BoardOverviewModel>()
            .Map(dest => dest.MemberCount, src => src.Members.Count);

        config.NewConfig<Board, BoardModel>();

        config.NewConfig<Category, CategoryModel>();

        config.NewConfig<BoardColumn, ColumnModel>();

        config.NewConfig<CreateCardRequest, Card>()
            .Map(dest => dest.CreatedAt, src => DateTime.Now);

        config.NewConfig<Card, CardModel>()
            .Map(dest => dest.CategoryIds, src => src.Categories.Select(c => c.Id).ToList());

        config.NewConfig<User, BoardMemberModel>()
            .Map(dest => dest.UserId, src => src.Id);

        // -----------------------------------------------------------------

        config.NewConfig<Row, RowInfo>()
            .Map(dest => dest.Cells, src => src.Cells.ToDictionary(
                c => c.ColumnId,
                c => CellValue(c)
            ));

        config.NewConfig<CreateTableRequest, Multitool.Domain.Entities.Table.Table>()
            .Map(dest => dest.CreatedAt, src => DateTime.Now)
            .Map(dest => dest.Columns, src => new List<TableColumn> { src.Column.Adapt<TableColumn>() });

        config.NewConfig<UpdateColumnOrderRequest, TableColumn>()
            .Map(dest => dest.Id, src => src.ColumnId);

        // -----------------------------------------------------------------

        config.NewConfig<CreateUserRequest, User>()
            .Map(dest => dest.IsActive, src => true)
            .Map(dest => dest.MustChangePassword, src => true)
            .Map(dest => dest.CreatedAt, src => DateTime.Now);
    }

    private static object? CellValue(Cell cell) =>
        cell.ValString is not null ? (object?)cell.ValString :
        cell.ValInt is not null ? (object?)cell.ValInt :
        cell.ValDec is not null ? (object?)cell.ValDec :
        cell.ValDate is not null ? (object?)cell.ValDate :
        cell.ValBool is not null ? (object?)cell.ValBool :
        null;
}
