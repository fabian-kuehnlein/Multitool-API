using System.Text;
using Mapster;
using Moq;
using Multitool.Application.Models.Calendar;
using Multitool.Application.Services.Calendar;
using Multitool.Domain.Entities.Calendar;
using Multitool.Domain.Entities.Shared;
using Multitool.Domain.Entities.Todo;
using Multitool.Domain.Exceptions;
using Multitool.Domain.Interfaces.Calendar;
using Multitool.Domain.Interfaces.Shared;
using Multitool.Domain.Interfaces.Todo;
using Multitool.Tests.Shared;
using Multitool.Tests.Shared.Assertions;

namespace Multitool.Application.Tests;

public class CalendarServiceTests
{
    private readonly Mock<ICalendarRepository> _calendarRepositoryMock;
    private readonly Mock<ITodoRepository> _todoRepositoryMock;
    private readonly Mock<ICategoryRepository> _categoryRepositoryMock;
    private readonly Mock<ICalendarApiClient> _apiClientMock;

    private List<CalendarEvent> _getEventsByRangeResponse;
    private List<Todo> _getTodosInRangeResponse;
    private List<CalendarEvent> _searchCalendarEventsResponse;
    private long _createEventResponse;
    private CalendarEvent? _getByIdResponse;
    private List<Holiday> _getHolidaysResponse;
    private List<CalendarEvent> _getEventsOlderThanResponse;
    private Category? _categoryGetByIdResponse;

    private static readonly int ID = CalendarTestData.DefaultEvent.Id;

    private CalendarEvent? _createdEvent;
    private CalendarEvent? _updatedEvent;

    public CalendarServiceTests()
    {
        MappingConfigBootstrapper.EnsureApplied();

        _calendarRepositoryMock = new Mock<ICalendarRepository>();
        _todoRepositoryMock = new Mock<ITodoRepository>();
        _categoryRepositoryMock = new Mock<ICategoryRepository>();
        _apiClientMock = new Mock<ICalendarApiClient>();

        _getEventsByRangeResponse = new List<CalendarEvent>();
        _getTodosInRangeResponse = new List<Todo>();
        _searchCalendarEventsResponse = new List<CalendarEvent>();
        _createEventResponse = 1L;
        _getByIdResponse = CalendarTestData.DefaultEvent;
        _getHolidaysResponse = new List<Holiday>();
        _getEventsOlderThanResponse = new List<CalendarEvent>();
        _categoryGetByIdResponse = CategoryTestData.DefaultCategory;
    }

    private CalendarService GetService()
    {
        _createdEvent = null;
        _updatedEvent = null;

        _calendarRepositoryMock.Reset();
        _todoRepositoryMock.Reset();
        _categoryRepositoryMock.Reset();
        _apiClientMock.Reset();

        _calendarRepositoryMock.Setup(r => r.GetEventsByRangeAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<string>()))
            .ReturnsAsync(_getEventsByRangeResponse);

        _todoRepositoryMock.Setup(r => r.GetTodosWithDueDateInRangeAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .ReturnsAsync(_getTodosInRangeResponse);

        _calendarRepositoryMock.Setup(r => r.SearchCalendarEventsAsync(It.IsAny<string>()))
            .ReturnsAsync(_searchCalendarEventsResponse);

        _calendarRepositoryMock.Setup(r => r.CreateEventAsync(It.IsAny<CalendarEvent>()))
            .Callback<CalendarEvent>(e => _createdEvent = e)
            .ReturnsAsync(_createEventResponse);

        _calendarRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(_getByIdResponse);

        _calendarRepositoryMock.Setup(r => r.UpdateEventAsync(It.IsAny<CalendarEvent>()))
            .Callback<CalendarEvent>(e => _updatedEvent = e)
            .Returns(Task.CompletedTask);

        _calendarRepositoryMock.Setup(r => r.DeleteEventAsync(It.IsAny<CalendarEvent>()))
            .Returns(Task.CompletedTask);

        _calendarRepositoryMock.Setup(r => r.GetEventsOlderThanAsync(It.IsAny<DateTime>()))
            .ReturnsAsync(_getEventsOlderThanResponse);

        _categoryRepositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(_categoryGetByIdResponse);

        _apiClientMock.Setup(a => a.GetHolidaysAsync(It.IsAny<string>()))
            .ReturnsAsync(_getHolidaysResponse);

        return new CalendarService(
            _calendarRepositoryMock.Object,
            _todoRepositoryMock.Object,
            _categoryRepositoryMock.Object,
            _apiClientMock.Object);
    }

    // GetEventsByRangeAsync
    [Fact]
    public async Task GetEventsByRangeAsync_WhenEventsAndTodosExist_ReturnsMergedList()
    {
        // Arrange
        var events = new List<CalendarEvent> { CalendarTestData.DefaultEvent };
        var todos = new List<Todo> { TodoTestData.DefaultTodo };

        var expected = events.Adapt<List<CalendarEventModel>>();
        expected.Add(new CalendarEventModel
        {
            Id = $"todo-{TodoTestData.DefaultTodo.Id}",
            Title = TodoTestData.DefaultTodo.Title,
            Note = TodoTestData.DefaultTodo.Description,
            StartDateTime = TodoTestData.DefaultTodo.DueDate!.Value,
            EndDateTime = TodoTestData.DefaultTodo.DueDate.Value.Date.AddDays(1),
            IsAllDay = true,
            CategoryId = TodoTestData.DefaultTodo.CategoryId,
            RecurrenceRule = null,
            RecurrenceEnd = null,
            IsTodo = true
        });

        _getEventsByRangeResponse = events;
        _getTodosInRangeResponse = todos;
        var service = GetService();

        // Act
        var result = await service.GetEventsByRangeAsync(DateTime.UtcNow, DateTime.UtcNow.AddDays(7), "");

        // Assert
        AssertEx.AreEqual(result, expected);

        _calendarRepositoryMock.Verify(r => r.GetEventsByRangeAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>(), ""), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();

        _todoRepositoryMock.Verify(r => r.GetTodosWithDueDateInRangeAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Once);
        _todoRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetEventsByRangeAsync_WhenOnlyEventsExist_ReturnsOnlyMappedEvents()
    {
        // Arrange
        var events = new List<CalendarEvent> { CalendarTestData.DefaultEvent };
        _getEventsByRangeResponse = events;
        var service = GetService();

        // Act
        var result = await service.GetEventsByRangeAsync(DateTime.UtcNow, DateTime.UtcNow.AddDays(7), "");

        // Assert
        AssertEx.AreEqual(result, events.Adapt<List<CalendarEventModel>>());

        _calendarRepositoryMock.Verify(r => r.GetEventsByRangeAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>(), ""), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();

        _todoRepositoryMock.Verify(r => r.GetTodosWithDueDateInRangeAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Once);
        _todoRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetEventsByRangeAsync_WhenTodoIsIncluded_MapsTodoFieldsCorrectly()
    {
        // Arrange
        var todo = TodoTestData.DefaultTodo;
        _getTodosInRangeResponse = new List<Todo> { todo };
        var service = GetService();

        // Act
        var result = await service.GetEventsByRangeAsync(DateTime.UtcNow, DateTime.UtcNow.AddDays(7), "");

        // Assert
        AssertEx.AreEqual(result, new List<CalendarEventModel>
        {
            new()
            {
                Id = $"todo-{todo.Id}",
                Title = todo.Title,
                Note = todo.Description,
                StartDateTime = todo.DueDate!.Value,
                EndDateTime = todo.DueDate.Value.Date.AddDays(1),
                IsAllDay = true,
                CategoryId = todo.CategoryId,
                RecurrenceRule = null,
                RecurrenceEnd = null,
                IsTodo = true
            }
        });

        _calendarRepositoryMock.Verify(r => r.GetEventsByRangeAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>(), ""), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();
        
        _todoRepositoryMock.Verify(r => r.GetTodosWithDueDateInRangeAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Once);
        _todoRepositoryMock.VerifyNoOtherCalls();
    }

    // SearchCalendarEventsAsync
    [Fact]
    public async Task SearchCalendarEventsAsync_WhenEventsExist_ReturnsMappedEventSearchResponses()
    {
        // Arrange
        var events = new List<CalendarEvent> { CalendarTestData.DefaultEvent };
        _searchCalendarEventsResponse = events;
        var service = GetService();

        // Act
        var result = await service.SearchCalendarEventsAsync("Meeting");

        // Assert
        AssertEx.AreEqual(result, events.Adapt<List<EventSearchResponseModel>>());

        _calendarRepositoryMock.Verify(r => r.SearchCalendarEventsAsync("Meeting"), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SearchCalendarEventsAsync_WhenRepositoryReturnsNoResults_ReturnsEmptyList()
    {
        // Arrange
        _searchCalendarEventsResponse = new List<CalendarEvent>();
        var service = GetService();

        // Act
        var result = await service.SearchCalendarEventsAsync("nonexistent");

        // Assert
        AssertEx.AreEqual(result, new List<EventSearchResponseModel>());

        _calendarRepositoryMock.Verify(r => r.SearchCalendarEventsAsync("nonexistent"), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    // CreateEventAsync
    [Fact]
    public async Task CreateEventAsync_WhenRequestIsValid_CallsRepositoryAdd()
    {
        // Arrange
        const long expectedId = 99L;
        var dto = CalendarTestData.DefaultCreateEvent;
        _createEventResponse = expectedId;
        var service = GetService();

        // Act
        var result = await service.CreateEventAsync(dto);

        // Assert
        AssertEx.AreEqual(result, expectedId);
        AssertEx.AreEqual(_createdEvent, new CalendarEvent
        {
            Title = dto.Title,
            Note = dto.Note,
            StartDateTime = dto.StartDateTime,
            EndDateTime = dto.EndDateTime,
            IsAllDay = dto.IsAllDay,
            CategoryId = dto.CategoryId,
            RecurrenceRule = dto.RecurrenceRule,
            RecurrenceEnd = dto.RecurrenceEnd
        });

        _calendarRepositoryMock.Verify(r => r.CreateEventAsync(It.Is<CalendarEvent>(e =>
            e.Title == dto.Title &&
            e.StartDateTime == dto.StartDateTime &&
            e.EndDateTime == dto.EndDateTime &&
            e.CategoryId == dto.CategoryId
        )), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();

        _categoryRepositoryMock.Verify(r => r.GetByIdAsync(dto.CategoryId), Times.Once);
        _categoryRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateEventAsync_WhenCategoryDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _categoryGetByIdResponse = null;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.CreateEventAsync(CalendarTestData.DefaultCreateEvent);

        // Assert
        await AssertEx.Throws<NotFoundException>(act);

        _calendarRepositoryMock.Verify(r => r.CreateEventAsync(It.IsAny<CalendarEvent>()), Times.Never);
        _calendarRepositoryMock.VerifyNoOtherCalls();

        _categoryRepositoryMock.Verify(r => r.GetByIdAsync(CalendarTestData.DefaultCreateEvent.CategoryId), Times.Once);
        _categoryRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateEventAsync_WhenCategoryIsNotAvailableForCalendarModule_ThrowsCategoryNotAvailableForModuleException()
    {
        // Arrange
        var category = CategoryTestData.DefaultCategory;
        category.ApplicableModules = [Multitool.Domain.Enums.AppModule.Todo];
        _categoryGetByIdResponse = category;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.CreateEventAsync(CalendarTestData.DefaultCreateEvent);

        // Assert
        await AssertEx.Throws<CategoryNotAvailableForModuleException>(act);

        _calendarRepositoryMock.Verify(r => r.CreateEventAsync(It.IsAny<CalendarEvent>()), Times.Never);
        _calendarRepositoryMock.VerifyNoOtherCalls();

        _categoryRepositoryMock.Verify(r => r.GetByIdAsync(CalendarTestData.DefaultCreateEvent.CategoryId), Times.Once);
        _categoryRepositoryMock.VerifyNoOtherCalls();
    }

    // UpdateEventAsync
    [Fact]
    public async Task UpdateEventAsync_WhenEventExists_UpdatesAllFields()
    {
        // Arrange
        var existing = CalendarTestData.DefaultEvent;
        var dto = CalendarTestData.DefaultUpdateEvent;

        _getByIdResponse = existing;
        var service = GetService();

        // Act
        await service.UpdateEventAsync(existing.Id, dto);

        // Assert
        AssertEx.AreEqual(_updatedEvent, new CalendarEvent
        {
            Id = existing.Id,
            UserId = existing.UserId,
            Title = dto.Title,
            Note = dto.Note,
            StartDateTime = dto.StartDateTime,
            EndDateTime = dto.EndDateTime,
            IsAllDay = dto.IsAllDay,
            CategoryId = dto.CategoryId,
            RecurrenceRule = dto.RecurrenceRule,
            RecurrenceEnd = dto.RecurrenceEnd
        });

        _calendarRepositoryMock.Verify(r => r.GetByIdAsync(ID), Times.Once);
        _calendarRepositoryMock.Verify(r => r.UpdateEventAsync(It.Is<CalendarEvent>(e =>
            e.Id == ID &&
            e.Title == dto.Title &&
            e.CategoryId == dto.CategoryId
        )), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();

        _categoryRepositoryMock.Verify(r => r.GetByIdAsync(dto.CategoryId), Times.Once);
        _categoryRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateEventAsync_WhenEventDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _getByIdResponse = null;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.UpdateEventAsync(99, CalendarTestData.DefaultUpdateEvent);

        // Assert
        await AssertEx.Throws<NotFoundException>(act);

        _calendarRepositoryMock.Verify(r => r.GetByIdAsync(99), Times.Once);
        _calendarRepositoryMock.Verify(r => r.UpdateEventAsync(It.IsAny<CalendarEvent>()), Times.Never);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateEventAsync_WhenCategoryIsNotAvailableForCalendarModule_ThrowsCategoryNotAvailableForModuleException()
    {
        // Arrange
        var category = CategoryTestData.DefaultCategory;
        category.ApplicableModules = [Multitool.Domain.Enums.AppModule.Todo];
        _categoryGetByIdResponse = category;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.UpdateEventAsync(ID, CalendarTestData.DefaultUpdateEvent);

        // Assert
        await AssertEx.Throws<CategoryNotAvailableForModuleException>(act);

        _calendarRepositoryMock.Verify(r => r.GetByIdAsync(ID), Times.Once);
        _calendarRepositoryMock.Verify(r => r.UpdateEventAsync(It.IsAny<CalendarEvent>()), Times.Never);
        _calendarRepositoryMock.VerifyNoOtherCalls();

        _categoryRepositoryMock.Verify(r => r.GetByIdAsync(CalendarTestData.DefaultUpdateEvent.CategoryId), Times.Once);
        _categoryRepositoryMock.VerifyNoOtherCalls();
    }

    // DeleteEventAsync
    [Fact]
    public async Task DeleteEventAsync_WhenEventExists_CallsRepositoryDelete()
    {
        // Arrange
        _getByIdResponse = CalendarTestData.DefaultEvent;
        var service = GetService();

        // Act
        await service.DeleteEventAsync(ID);

        // Assert
        _calendarRepositoryMock.Verify(r => r.GetByIdAsync(ID), Times.Once);
        _calendarRepositoryMock.Verify(r => r.DeleteEventAsync(_getByIdResponse!), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeleteEventAsync_WhenEventDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _getByIdResponse = null;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.DeleteEventAsync(ID);

        // Assert
        await AssertEx.Throws<NotFoundException>(act);

        _calendarRepositoryMock.Verify(r => r.GetByIdAsync(ID), Times.Once);
        _calendarRepositoryMock.Verify(r => r.DeleteEventAsync(It.IsAny<CalendarEvent>()), Times.Never);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    // GetHolidaysAsync
    [Fact]
    public async Task GetHolidaysAsync_WhenHolidaysExist_ReturnsMappedHolidays()
    {
        // Arrange
        var holidays = new List<Holiday> { CalendarTestData.DefaultHoliday };
        _getHolidaysResponse = holidays;
        var service = GetService();

        // Act
        var result = await service.GetHolidaysAsync("2026");

        // Assert
        AssertEx.AreEqual(result, holidays.Adapt<List<HolidayModel>>());

        _apiClientMock.Verify(a => a.GetHolidaysAsync("2026"), Times.Once);
        _apiClientMock.VerifyNoOtherCalls();
        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetHolidaysAsync_WhenApiReturnsNoHolidays_ThrowsNotFoundException()
    {
        // Arrange
        _getHolidaysResponse = new List<Holiday>();
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.GetHolidaysAsync("2026");

        // Assert
        await AssertEx.Throws<NotFoundException>(act);

        _apiClientMock.Verify(a => a.GetHolidaysAsync("2026"), Times.Once);
        _apiClientMock.VerifyNoOtherCalls();
        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
    }

    // GenerateIcsFileAsync
    [Fact]
    public async Task GenerateIcsFileAsync_WhenEndDateTimeIsSet_ReturnsIcsWithEventDetails()
    {
        // Arrange
        var calendarEvent = CalendarTestData.DefaultIcalEvent;
        var service = GetService();

        // Act
        var result = await service.GenerateIcsFileAsync(calendarEvent);
        var ics = Encoding.UTF8.GetString(result);

        // Assert
        AssertEx.AreEqual(true, ics.Contains("SUMMARY:Team Meeting"));
        AssertEx.AreEqual(true, ics.Contains("DESCRIPTION:Besprechung Projekt Updates"));
        AssertEx.AreEqual(true, ics.Contains("DTSTART:20260601T090000Z"));
        AssertEx.AreEqual(true, ics.Contains("DTEND:20260601T100000Z"));

        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
        _apiClientMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GenerateIcsFileAsync_WhenEndDateTimeIsNull_AddsOneHourToStartAsEnd()
    {
        // Arrange
        var calendarEvent = CalendarTestData.DefaultIcalEvent with { EndDateTime = null };
        var service = GetService();

        // Act
        var result = await service.GenerateIcsFileAsync(calendarEvent);
        var ics = Encoding.UTF8.GetString(result);

        // Assert
        AssertEx.AreEqual(true, ics.Contains("DTSTART:20260601T090000Z"));
        AssertEx.AreEqual(true, ics.Contains("DTEND:20260601T100000Z"));

        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
        _apiClientMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GenerateIcsFileAsync_WhenEndDateTimeEqualsStartDateTime_AddsOneHourToEnd()
    {
        // Arrange
        var calendarEvent = CalendarTestData.DefaultIcalEvent with
        {
            EndDateTime = CalendarTestData.DefaultIcalEvent.StartDateTime
        };
        var service = GetService();

        // Act
        var result = await service.GenerateIcsFileAsync(calendarEvent);
        var ics = Encoding.UTF8.GetString(result);

        // Assert
        AssertEx.AreEqual(true, ics.Contains("DTSTART:20260601T090000Z"));
        AssertEx.AreEqual(true, ics.Contains("DTEND:20260601T100000Z"));

        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
        _apiClientMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GenerateIcsFileAsync_WhenNoteIsNull_SetsEmptyDescription()
    {
        // Arrange
        var calendarEvent = CalendarTestData.DefaultIcalEvent with { Note = null };
        var service = GetService();

        // Act
        var result = await service.GenerateIcsFileAsync(calendarEvent);
        var ics = Encoding.UTF8.GetString(result);

        // Assert
        AssertEx.AreEqual(true, ics.Contains("SUMMARY:Team Meeting"));
        AssertEx.AreEqual(true, ics.Contains("DESCRIPTION:"));

        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
        _apiClientMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GenerateIcsFileAsync_WhenEndDateTimeIsBeforeStartDateTime_AddsOneHourToEnd()
    {
        // Arrange
        var calendarEvent = CalendarTestData.DefaultIcalEvent with
        {
            EndDateTime = CalendarTestData.DefaultIcalEvent.StartDateTime.AddMinutes(-30)
        };
        var service = GetService();

        // Act
        var result = await service.GenerateIcsFileAsync(calendarEvent);
        var ics = Encoding.UTF8.GetString(result);

        // Assert
        AssertEx.AreEqual(true, ics.Contains("DTSTART:20260601T090000Z"));
        AssertEx.AreEqual(true, ics.Contains("DTEND:20260601T093000Z"));

        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
        _apiClientMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GenerateIcsFileAsync_WhenDatesAreLocal_ConvertsToUtcInIcs()
    {
        // Arrange
        var calendarEvent = CalendarTestData.DefaultIcalEvent with
        {
            StartDateTime = new DateTimeOffset(2026, 6, 1, 9, 0, 0, TimeSpan.FromHours(2)),
            EndDateTime = new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.FromHours(2))
        };
        var service = GetService();

        // Act
        var result = await service.GenerateIcsFileAsync(calendarEvent);
        var ics = Encoding.UTF8.GetString(result);

        // Assert
        var startLine = ics.Split('\n').First(l => l.StartsWith("DTSTART:")).Trim();
        var endLine = ics.Split('\n').First(l => l.StartsWith("DTEND:")).Trim();
        AssertEx.AreEqual("DTSTART:20260601T070000Z", startLine);
        AssertEx.AreEqual("DTEND:20260601T080000Z", endLine);

        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
        _apiClientMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GenerateIcsFileAsync_WhenEventIsAllDay_UsesDateValues()
    {
        // Arrange
        var calendarEvent = CalendarTestData.DefaultIcalEvent with
        {
            IsAllDay = true,
            StartDateTime = new DateTimeOffset(2026, 11, 5, 0, 0, 0, TimeSpan.FromHours(1)),
            EndDateTime = new DateTimeOffset(2026, 11, 6, 0, 0, 0, TimeSpan.FromHours(1))
        };
        var service = GetService();

        // Act
        var result = await service.GenerateIcsFileAsync(calendarEvent);
        var ics = Encoding.UTF8.GetString(result);

        // Assert
        Assert.Contains("DTSTART;VALUE=DATE:20261105", ics);
        Assert.Contains("DTEND;VALUE=DATE:20261106", ics);
        Assert.DoesNotContain("DTSTART:", ics);
        Assert.DoesNotContain("DTEND:", ics);

        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
        _apiClientMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GenerateIcsFileAsync_WhenAllDayEndDateTimeIsNull_UsesNextDayAsEnd()
    {
        // Arrange
        var calendarEvent = CalendarTestData.DefaultIcalEvent with
        {
            IsAllDay = true,
            StartDateTime = new DateTimeOffset(2026, 11, 5, 0, 0, 0, TimeSpan.FromHours(1)),
            EndDateTime = null
        };
        var service = GetService();

        // Act
        var result = await service.GenerateIcsFileAsync(calendarEvent);
        var ics = Encoding.UTF8.GetString(result);

        // Assert
        Assert.Contains("DTSTART;VALUE=DATE:20261105", ics);
        Assert.Contains("DTEND;VALUE=DATE:20261106", ics);

        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
        _apiClientMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GenerateIcsFileAsync_WhenAllDayEndIsNotAfterStart_UsesNextDayAsEnd()
    {
        // Arrange
        var calendarEvent = CalendarTestData.DefaultIcalEvent with
        {
            IsAllDay = true,
            StartDateTime = new DateTimeOffset(2026, 11, 5, 0, 0, 0, TimeSpan.FromHours(1)),
            EndDateTime = new DateTimeOffset(2026, 11, 5, 0, 0, 0, TimeSpan.FromHours(1))
        };
        var service = GetService();

        // Act
        var result = await service.GenerateIcsFileAsync(calendarEvent);
        var ics = Encoding.UTF8.GetString(result);

        // Assert
        Assert.Contains("DTSTART;VALUE=DATE:20261105", ics);
        Assert.Contains("DTEND;VALUE=DATE:20261106", ics);

        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
        _apiClientMock.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(2)]
    [InlineData(-5)]
    public async Task GenerateIcsFileAsync_WhenAllDayStartHasOffset_PreservesLocalDate(int offsetHours)
    {
        // Arrange
        var offset = TimeSpan.FromHours(offsetHours);
        var calendarEvent = CalendarTestData.DefaultIcalEvent with
        {
            IsAllDay = true,
            StartDateTime = new DateTimeOffset(2026, 11, 5, 0, 0, 0, offset),
            EndDateTime = new DateTimeOffset(2026, 11, 6, 0, 0, 0, offset)
        };
        var service = GetService();

        // Act
        var result = await service.GenerateIcsFileAsync(calendarEvent);
        var ics = Encoding.UTF8.GetString(result);

        // Assert
        Assert.Contains("DTSTART;VALUE=DATE:20261105", ics);
        Assert.Contains("DTEND;VALUE=DATE:20261106", ics);

        _calendarRepositoryMock.VerifyNoOtherCalls();
        _todoRepositoryMock.VerifyNoOtherCalls();
        _apiClientMock.VerifyNoOtherCalls();
    }

    // DeletePastEventsAsync
    [Fact]
    public async Task DeletePastEventsAsync_WhenNonRecurringEventIsOldEnough_DeletesEvent()
    {
        // Arrange
        var threshold = DateTime.Now.AddMonths(-3);
        var oldEvent = CalendarTestData.DefaultEvent;
        oldEvent.StartDateTime = threshold.AddDays(-10);
        oldEvent.EndDateTime = threshold.AddDays(-5);
        oldEvent.RecurrenceRule = null;

        _getEventsOlderThanResponse = new List<CalendarEvent> { oldEvent };
        var service = GetService();

        // Act
        await service.DeletePastEventsAsync(3);

        // Assert
        _calendarRepositoryMock.Verify(r => r.GetEventsOlderThanAsync(It.IsAny<DateTime>()), Times.Once);
        _calendarRepositoryMock.Verify(r => r.DeleteEventAsync(oldEvent), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeletePastEventsAsync_WhenNonRecurringEventIsNotOldEnough_DoesNotDelete()
    {
        // Arrange
        var threshold = DateTime.Now.AddMonths(-3);
        var recentEvent = CalendarTestData.DefaultEvent;
        recentEvent.StartDateTime = threshold.AddDays(5);
        recentEvent.EndDateTime = threshold.AddDays(10);
        recentEvent.RecurrenceRule = null;

        _getEventsOlderThanResponse = new List<CalendarEvent> { recentEvent };
        var service = GetService();

        // Act
        await service.DeletePastEventsAsync(3);

        // Assert
        _calendarRepositoryMock.Verify(r => r.GetEventsOlderThanAsync(It.IsAny<DateTime>()), Times.Once);
        _calendarRepositoryMock.Verify(r => r.DeleteEventAsync(It.IsAny<CalendarEvent>()), Times.Never);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeletePastEventsAsync_WhenEventHasNoEndDate_UsesStartDateAsThreshold()
    {
        // Arrange
        var threshold = DateTime.Now.AddMonths(-3);
        var eventWithoutEnd = CalendarTestData.DefaultEvent;
        eventWithoutEnd.StartDateTime = threshold.AddDays(-1);
        eventWithoutEnd.EndDateTime = null;
        eventWithoutEnd.RecurrenceRule = null;

        _getEventsOlderThanResponse = new List<CalendarEvent> { eventWithoutEnd };
        var service = GetService();

        // Act
        await service.DeletePastEventsAsync(3);

        // Assert
        _calendarRepositoryMock.Verify(r => r.GetEventsOlderThanAsync(It.IsAny<DateTime>()), Times.Once);
        _calendarRepositoryMock.Verify(r => r.DeleteEventAsync(eventWithoutEnd), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeletePastEventsAsync_WhenRecurringEventHasNoRecurrenceEnd_DoesNotDelete()
    {
        // Arrange
        var oldEvent = CalendarTestData.DefaultEvent;
        oldEvent.StartDateTime = DateTime.Now.AddYears(-2);
        oldEvent.RecurrenceRule = "FREQ=WEEKLY";
        oldEvent.RecurrenceEnd = null;

        _getEventsOlderThanResponse = new List<CalendarEvent> { oldEvent };
        var service = GetService();

        // Act
        await service.DeletePastEventsAsync(3);

        // Assert
        _calendarRepositoryMock.Verify(r => r.GetEventsOlderThanAsync(It.IsAny<DateTime>()), Times.Once);
        _calendarRepositoryMock.Verify(r => r.DeleteEventAsync(It.IsAny<CalendarEvent>()), Times.Never);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeletePastEventsAsync_WhenRecurrenceEndIsOldEnough_DeletesRecurringEvent()
    {
        // Arrange
        var threshold = DateTime.Now.AddMonths(-3);
        var oldRecurring = CalendarTestData.DefaultEvent;
        oldRecurring.StartDateTime = threshold.AddYears(-1);
        oldRecurring.RecurrenceRule = "FREQ=WEEKLY";
        oldRecurring.RecurrenceEnd = threshold.AddDays(-1);

        _getEventsOlderThanResponse = new List<CalendarEvent> { oldRecurring };
        var service = GetService();

        // Act
        await service.DeletePastEventsAsync(3);

        // Assert
        _calendarRepositoryMock.Verify(r => r.GetEventsOlderThanAsync(It.IsAny<DateTime>()), Times.Once);
        _calendarRepositoryMock.Verify(r => r.DeleteEventAsync(oldRecurring), Times.Once);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeletePastEventsAsync_WhenRecurrenceEndIsNotOldEnough_DoesNotDelete()
    {
        // Arrange
        var threshold = DateTime.Now.AddMonths(-3);
        var activeRecurring = CalendarTestData.DefaultEvent;
        activeRecurring.StartDateTime = threshold.AddYears(-1);
        activeRecurring.RecurrenceRule = "FREQ=WEEKLY";
        activeRecurring.RecurrenceEnd = threshold.AddDays(10);

        _getEventsOlderThanResponse = new List<CalendarEvent> { activeRecurring };
        var service = GetService();

        // Act
        await service.DeletePastEventsAsync(3);

        // Assert
        _calendarRepositoryMock.Verify(r => r.GetEventsOlderThanAsync(It.IsAny<DateTime>()), Times.Once);
        _calendarRepositoryMock.Verify(r => r.DeleteEventAsync(It.IsAny<CalendarEvent>()), Times.Never);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeletePastEventsAsync_WhenNoEventsExist_DoesNotCallDelete()
    {
        // Arrange
        _getEventsOlderThanResponse = new List<CalendarEvent>();
        var service = GetService();

        // Act
        await service.DeletePastEventsAsync(3);

        // Assert
        _calendarRepositoryMock.Verify(r => r.GetEventsOlderThanAsync(It.IsAny<DateTime>()), Times.Once);
        _calendarRepositoryMock.Verify(r => r.DeleteEventAsync(It.IsAny<CalendarEvent>()), Times.Never);
        _calendarRepositoryMock.VerifyNoOtherCalls();
    }
}
