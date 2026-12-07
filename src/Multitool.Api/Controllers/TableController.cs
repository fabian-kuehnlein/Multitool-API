using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Multitool.Application.Interfaces.Table;
using Multitool.Application.Models.Table;

namespace Multitool.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TableController(ITableService tableService) : ControllerBase
{
    /// <summary>
    /// Returns all tables with name and id.
    /// </summary>
    [Authorize]
    [HttpGet("tables")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTableList()
    {
        var tables = await tableService.GetTableListAsync();
        return Ok(tables);
    }

    /// <summary>
    /// Returns a single table with its columns and rows.
    /// </summary>
    [Authorize]
    [HttpGet("tables/{id}")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTable([FromRoute] long id)
    {
        var table = await tableService.GetTableAsync(id);
        return Ok(table);
    }

    /// <summary>
    /// Creates a new table with an initial column.
    /// </summary>
    [Authorize]
    [HttpPost("tables")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateTable([FromBody] CreateTableRequest request)
    {
        var id = await tableService.CreateTableAsync(request);
        return StatusCode(StatusCodes.Status201Created, id);
    }

    /// <summary>
    /// Renames a table.
    /// </summary>
    [Authorize]
    [HttpPut("tables/{id}")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateTable([FromRoute] long id, [FromBody] UpdateTableRequest request)
    {
        await tableService.UpdateTableAsync(id, request);
        return NoContent();
    }

    /// <summary>
    /// Deletes a table including all its columns and rows.
    /// </summary>
    [Authorize]
    [HttpDelete("tables/{id}")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteTable([FromRoute] long id)
    {
        await tableService.DeleteTableAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Adds a new default column to a table.
    /// </summary>
    [Authorize]
    [HttpPost("tables/{tableId}/columns")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateColumn([FromRoute] long tableId)
    {
        await tableService.CreateColumnAsync(tableId);
        return NoContent();
    }

    /// <summary>
    /// Updates name, type and order of a column.
    /// </summary>
    [Authorize]
    [HttpPut("columns/{id}")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateColumn([FromRoute] long id, [FromBody] UpdateColumnRequest request)
    {
        await tableService.UpdateColumnAsync(id, request);
        return NoContent();
    }

    /// <summary>
    /// Updates the order of multiple columns at once.
    /// </summary>
    [Authorize]
    [HttpPut("columns/order")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateColumnOrder([FromBody] List<UpdateColumnOrderRequest> columns)
    {
        await tableService.UpdateColumnOrderAsync(columns);
        return NoContent();
    }

    /// <summary>
    /// Deletes a column and all its cell data.
    /// </summary>
    [Authorize]
    [HttpDelete("tables/{tableId}/columns/{columnId}")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteColumn([FromRoute] long tableId, [FromRoute] long columnId)
    {
        await tableService.DeleteColumnAsync(tableId, columnId);
        return NoContent();
    }

    /// <summary>
    /// Adds a new empty row to a table.
    /// </summary>
    [Authorize]
    [HttpPost("tables/{tableId}/rows")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateRow([FromRoute] long tableId)
    {
        await tableService.CreateRowAsync(tableId);
        return NoContent();
    }

    /// <summary>
    /// Updates the order of multiple rows at once.
    /// </summary>
    [Authorize]
    [HttpPut("rows/order")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateRowOrder([FromBody] List<RowOrderUpdateRequest> rows)
    {
        await tableService.UpdateRowOrderAsync(rows);
        return NoContent();
    }

    /// <summary>
    /// Deletes multiple rows by id.
    /// </summary>
    [Authorize]
    [HttpDelete("tables/{tableId}/rows")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteRows([FromRoute] long tableId, [FromBody] List<long> rowIds)
    {
        await tableService.DeleteRowsAsync(tableId, rowIds);
        return NoContent();
    }

    /// <summary>
    /// Creates or updates a single cell value.
    /// </summary>
    [Authorize]
    [HttpPut("rows/{rowId}/cells/{columnId}")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SetCell([FromRoute] long rowId, [FromRoute] long columnId, [FromBody] object? newValue)
    {
        await tableService.UpsertCellAsync(rowId, columnId, newValue);
        return NoContent();
    }
}
