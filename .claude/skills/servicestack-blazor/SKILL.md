---
name: servicestack-blazor
description: Build Blazor UI that calls ServiceStack APIs with the ServiceStack.Blazor components. Use when a .razor page or component needs to load or save data, show API errors, render forms, inputs, data grids or CRUD screens, or require users to be signed in.
---

# ServiceStack Blazor UI

`AGENTS.md` has the rules for this project. Follow it where it differs from this skill.

Call APIs with the C# Request DTOs in `MyApp.ServiceModel`. There are no generated DTOs to update.

## Choose the simplest option

| Need | Use |
|---|---|
| Full CRUD screen for a table | `<AutoQueryGrid Model="Booking" Apis="Apis.AutoQuery<QueryBookings,CreateBooking,UpdateBooking,DeleteBooking>()" />` |
| Create form | `<AutoCreateForm Model="Booking" ApiType="typeof(CreateBooking)" Save="..." Done="..." />` |
| Edit form, with delete | `<AutoEditForm Model="Booking" Edit="booking" ApiType="typeof(UpdateBooking)" DeleteApiType="typeof(DeleteBooking)" Save="..." Done="..." />` |
| Custom form | Input components, below |
| Table of results | `<DataGrid Model="Booking" Items="bookings" />` |

Auto components are generated from the API's metadata, so change labels, input types and validation on the C# DTOs. Customize grid columns with `<Columns>` and `<Column Field="(Booking x) => x.Name">`.

## Call APIs

Inherit from `AppComponentBase` and use `ApiAsync()`. It **doesn't throw** for API errors, so don't use `try/catch`. It returns either a `Response` or an `Error`:

```razor
@page "/bookings/new"
@attribute [Authorize(Roles = "Employee")]
@rendermode RenderMode.InteractiveServer
@inherits AppComponentBase

<PageTitle>New Booking</PageTitle>
<Heading1>New Booking</Heading1>

<form @onsubmit="OnSubmit" @onsubmit:preventDefault>
    <CascadingValue Value="error">
        <ErrorSummary Except="@VisibleFields" />
        <TextInput @bind-Value="request.Name" />
        <SelectInput @bind-Value="request.RoomType" Options="Enum.GetValues<RoomType>()" />
        <PrimaryButton type="submit">Save</PrimaryButton>
    </CascadingValue>
</form>

@if (id != null)
{
    <p>Created booking @id</p>
}

@code {
    static readonly string[] VisibleFields = [nameof(CreateBooking.Name), nameof(CreateBooking.RoomType)];

    CreateBooking request = new() { RoomNumber = 1, Cost = 100, BookingStartDate = DateTime.UtcNow };
    ResponseStatus? error;
    string? id;

    async Task OnSubmit()
    {
        var api = await ApiAsync(request);
        error = api.Error;
        id = api.Response?.Id;
    }
}
```

- `<CascadingValue>` gives the inputs the API's error. Errors for a field are shown next to its input, and `ErrorSummary` shows the rest. `Except` lists the fields that show their own errors
- Validation is on the Request DTO. Don't repeat it in the component
- Load data in `OnInitializedAsync()`. With prerendering, it runs twice
- Query APIs return `Response.Results`. `Response.Total` is 0 unless you set `Include = "total"`

## Interactivity

Event handlers, `@bind` and the grids and forms above need an interactive render mode, like `@rendermode RenderMode.InteractiveServer`. Without one the page is static HTML and clicks do nothing. If `Program.cs` doesn't call `AddInteractiveServerRenderMode()`, the App only uses static rendering, so see `AGENTS.md` for how it adds interactive UI.

## Authentication

- Protect pages with `@attribute [Authorize]` or `[Authorize(Roles = "Employee")]`
- Use `<AuthorizeView>` to show or hide part of a page, or inherit `AppAuthComponentBase` for `User` and `IsAuthenticated`
- This only protects the page. The API also needs its own `[ValidateHasRole]` attribute

Examples for all components: [blazor-gallery.servicestack.net](https://blazor-gallery.servicestack.net)
