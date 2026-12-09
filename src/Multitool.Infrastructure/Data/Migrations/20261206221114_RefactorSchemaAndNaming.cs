using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Multitool.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RefactorSchemaAndNaming : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_board_columns_boards_board_id",
                schema: "kanban",
                table: "board_columns");

            migrationBuilder.DropForeignKey(
                name: "FK_cards_board_columns_column_id",
                schema: "kanban",
                table: "cards");

            migrationBuilder.DropForeignKey(
                name: "fk_custom_cells_column_id",
                schema: "custom",
                table: "cells");

            migrationBuilder.DropForeignKey(
                name: "fk_custom_cells_row_id",
                schema: "custom",
                table: "cells");

            migrationBuilder.DropForeignKey(
                name: "fk_custom_columns_table_id",
                schema: "custom",
                table: "columns");

            migrationBuilder.DropForeignKey(
                name: "fk_custom_rows_table_id",
                schema: "custom",
                table: "rows");

            migrationBuilder.DropPrimaryKey(
                name: "pk_columns",
                schema: "custom",
                table: "columns");

            migrationBuilder.DropPrimaryKey(
                name: "pk_calendar_events",
                schema: "public",
                table: "calendar_events");

            migrationBuilder.DropPrimaryKey(
                name: "pk_board_columns",
                schema: "kanban",
                table: "board_columns");

            migrationBuilder.EnsureSchema(
                name: "shared");

            migrationBuilder.EnsureSchema(
                name: "table");

            migrationBuilder.EnsureSchema(
                name: "calendar");

            migrationBuilder.EnsureSchema(
                name: "identity");

            migrationBuilder.RenameTable(
                name: "users",
                schema: "public",
                newName: "users",
                newSchema: "identity");

            migrationBuilder.RenameTable(
                name: "tables",
                schema: "custom",
                newName: "tables",
                newSchema: "table");

            migrationBuilder.RenameTable(
                name: "settings",
                schema: "public",
                newName: "settings",
                newSchema: "shared");

            migrationBuilder.RenameTable(
                name: "rows",
                schema: "custom",
                newName: "rows",
                newSchema: "table");

            migrationBuilder.RenameTable(
                name: "columns",
                schema: "custom",
                newName: "columns",
                newSchema: "table");

            migrationBuilder.RenameTable(
                name: "cells",
                schema: "custom",
                newName: "cells",
                newSchema: "table");

            migrationBuilder.RenameTable(
                name: "categories",
                schema: "public",
                newName: "categories",
                newSchema: "shared");

            migrationBuilder.RenameTable(
                name: "calendar_events",
                schema: "public",
                newName: "events",
                newSchema: "calendar");

            migrationBuilder.RenameTable(
                name: "board_columns",
                schema: "kanban",
                newName: "columns",
                newSchema: "kanban");

            migrationBuilder.RenameColumn(
                name: "work_day_id",
                schema: "worktime",
                table: "work_days",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "todo_title",
                schema: "public",
                table: "todos",
                newName: "title");

            migrationBuilder.RenameColumn(
                name: "todo_description",
                schema: "public",
                table: "todos",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "todo_id",
                schema: "public",
                table: "todos",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "card_id",
                schema: "kanban",
                table: "cards",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "board_id",
                schema: "kanban",
                table: "boards",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "table_name",
                schema: "table",
                table: "tables",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "table_id",
                schema: "table",
                table: "tables",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "setting_id",
                schema: "shared",
                table: "settings",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "row_id",
                schema: "table",
                table: "rows",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "column_id",
                schema: "table",
                table: "columns",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "category_name",
                schema: "shared",
                table: "categories",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "category_id",
                schema: "shared",
                table: "categories",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "event_title",
                schema: "calendar",
                table: "events",
                newName: "title");

            migrationBuilder.RenameColumn(
                name: "event_note",
                schema: "calendar",
                table: "events",
                newName: "note");

            migrationBuilder.RenameColumn(
                name: "event_id",
                schema: "calendar",
                table: "events",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "ix_calendar_events_category_id",
                schema: "calendar",
                table: "events",
                newName: "ix_events_category_id");

            migrationBuilder.RenameColumn(
                name: "column_id",
                schema: "kanban",
                table: "columns",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "ix_board_columns_board_id_position",
                schema: "kanban",
                table: "columns",
                newName: "ix_columns_board_id_position");

            migrationBuilder.AddPrimaryKey(
                name: "pk_columns1",
                schema: "table",
                table: "columns",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_events",
                schema: "calendar",
                table: "events",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_columns",
                schema: "kanban",
                table: "columns",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_cards_columns_column_id",
                schema: "kanban",
                table: "cards",
                column: "column_id",
                principalSchema: "kanban",
                principalTable: "columns",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_table_cells_column_id",
                schema: "table",
                table: "cells",
                column: "column_id",
                principalSchema: "table",
                principalTable: "columns",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_table_cells_row_id",
                schema: "table",
                table: "cells",
                column: "row_id",
                principalSchema: "table",
                principalTable: "rows",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_columns_boards_board_id",
                schema: "kanban",
                table: "columns",
                column: "board_id",
                principalSchema: "kanban",
                principalTable: "boards",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_table_columns_table_id",
                schema: "table",
                table: "columns",
                column: "table_id",
                principalSchema: "table",
                principalTable: "tables",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_table_rows_table_id",
                schema: "table",
                table: "rows",
                column: "table_id",
                principalSchema: "table",
                principalTable: "tables",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.Sql(
                """
                UPDATE shared.categories
                SET applicable_modules = array_replace(applicable_modules, 'customtable', 'table')
                WHERE 'customtable' = ANY(applicable_modules);
                """);

            migrationBuilder.Sql(
                """
                UPDATE shared.categories
                SET applicable_modules = '{}'
                WHERE applicable_modules @> ARRAY['calendar','table','todo','worktimeplanner','kanban']::text[]
                  AND cardinality(applicable_modules) = 5;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE shared.categories
                SET applicable_modules = ARRAY['calendar','customtable','todo','worktimeplanner','kanban']::text[]
                WHERE applicable_modules = '{}';
                """);

            migrationBuilder.Sql(
                """
                UPDATE shared.categories
                SET applicable_modules = array_replace(applicable_modules, 'table', 'customtable')
                WHERE 'table' = ANY(applicable_modules);
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_cards_columns_column_id",
                schema: "kanban",
                table: "cards");

            migrationBuilder.DropForeignKey(
                name: "fk_table_cells_column_id",
                schema: "table",
                table: "cells");

            migrationBuilder.DropForeignKey(
                name: "fk_table_cells_row_id",
                schema: "table",
                table: "cells");

            migrationBuilder.DropForeignKey(
                name: "FK_columns_boards_board_id",
                schema: "kanban",
                table: "columns");

            migrationBuilder.DropForeignKey(
                name: "fk_table_columns_table_id",
                schema: "table",
                table: "columns");

            migrationBuilder.DropForeignKey(
                name: "fk_table_rows_table_id",
                schema: "table",
                table: "rows");

            migrationBuilder.DropPrimaryKey(
                name: "pk_columns1",
                schema: "table",
                table: "columns");

            migrationBuilder.DropPrimaryKey(
                name: "pk_events",
                schema: "calendar",
                table: "events");

            migrationBuilder.DropPrimaryKey(
                name: "pk_columns",
                schema: "kanban",
                table: "columns");

            migrationBuilder.EnsureSchema(
                name: "custom");

            migrationBuilder.RenameTable(
                name: "users",
                schema: "identity",
                newName: "users",
                newSchema: "public");

            migrationBuilder.RenameTable(
                name: "tables",
                schema: "table",
                newName: "tables",
                newSchema: "custom");

            migrationBuilder.RenameTable(
                name: "settings",
                schema: "shared",
                newName: "settings",
                newSchema: "public");

            migrationBuilder.RenameTable(
                name: "rows",
                schema: "table",
                newName: "rows",
                newSchema: "custom");

            migrationBuilder.RenameTable(
                name: "columns",
                schema: "table",
                newName: "columns",
                newSchema: "custom");

            migrationBuilder.RenameTable(
                name: "cells",
                schema: "table",
                newName: "cells",
                newSchema: "custom");

            migrationBuilder.RenameTable(
                name: "categories",
                schema: "shared",
                newName: "categories",
                newSchema: "public");

            migrationBuilder.RenameTable(
                name: "events",
                schema: "calendar",
                newName: "calendar_events",
                newSchema: "public");

            migrationBuilder.RenameTable(
                name: "columns",
                schema: "kanban",
                newName: "board_columns",
                newSchema: "kanban");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "worktime",
                table: "work_days",
                newName: "work_day_id");

            migrationBuilder.RenameColumn(
                name: "title",
                schema: "public",
                table: "todos",
                newName: "todo_title");

            migrationBuilder.RenameColumn(
                name: "description",
                schema: "public",
                table: "todos",
                newName: "todo_description");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "public",
                table: "todos",
                newName: "todo_id");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "kanban",
                table: "cards",
                newName: "card_id");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "kanban",
                table: "boards",
                newName: "board_id");

            migrationBuilder.RenameColumn(
                name: "name",
                schema: "custom",
                table: "tables",
                newName: "table_name");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "custom",
                table: "tables",
                newName: "table_id");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "public",
                table: "settings",
                newName: "setting_id");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "custom",
                table: "rows",
                newName: "row_id");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "custom",
                table: "columns",
                newName: "column_id");

            migrationBuilder.RenameColumn(
                name: "name",
                schema: "public",
                table: "categories",
                newName: "category_name");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "public",
                table: "categories",
                newName: "category_id");

            migrationBuilder.RenameColumn(
                name: "title",
                schema: "public",
                table: "calendar_events",
                newName: "event_title");

            migrationBuilder.RenameColumn(
                name: "note",
                schema: "public",
                table: "calendar_events",
                newName: "event_note");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "public",
                table: "calendar_events",
                newName: "event_id");

            migrationBuilder.RenameIndex(
                name: "ix_events_category_id",
                schema: "public",
                table: "calendar_events",
                newName: "ix_calendar_events_category_id");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "kanban",
                table: "board_columns",
                newName: "column_id");

            migrationBuilder.RenameIndex(
                name: "ix_columns_board_id_position",
                schema: "kanban",
                table: "board_columns",
                newName: "ix_board_columns_board_id_position");

            migrationBuilder.AddPrimaryKey(
                name: "pk_columns",
                schema: "custom",
                table: "columns",
                column: "column_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_calendar_events",
                schema: "public",
                table: "calendar_events",
                column: "event_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_board_columns",
                schema: "kanban",
                table: "board_columns",
                column: "column_id");

            migrationBuilder.AddForeignKey(
                name: "FK_board_columns_boards_board_id",
                schema: "kanban",
                table: "board_columns",
                column: "board_id",
                principalSchema: "kanban",
                principalTable: "boards",
                principalColumn: "board_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cards_board_columns_column_id",
                schema: "kanban",
                table: "cards",
                column: "column_id",
                principalSchema: "kanban",
                principalTable: "board_columns",
                principalColumn: "column_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_custom_cells_column_id",
                schema: "custom",
                table: "cells",
                column: "column_id",
                principalSchema: "custom",
                principalTable: "columns",
                principalColumn: "column_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_custom_cells_row_id",
                schema: "custom",
                table: "cells",
                column: "row_id",
                principalSchema: "custom",
                principalTable: "rows",
                principalColumn: "row_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_custom_columns_table_id",
                schema: "custom",
                table: "columns",
                column: "table_id",
                principalSchema: "custom",
                principalTable: "tables",
                principalColumn: "table_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_custom_rows_table_id",
                schema: "custom",
                table: "rows",
                column: "table_id",
                principalSchema: "custom",
                principalTable: "tables",
                principalColumn: "table_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
