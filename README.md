# Morpankh

A peacock-themed Blazor component library for .NET 11, with light and dark themes, form validation and a demo app. *Morpankh* means “peacock feather” in Hindi.

## Components

| Component | Purpose |
|---|---|
| `MpButton` | Primary, secondary and danger buttons with a loading state |
| `MpBadge` | Small highlighted label |
| `MpCard` | Content card with optional title and media |
| `MpTextField` | Text input with `EditForm` validation |
| `MpSelect` | Drop-down with `EditForm` validation |
| `MpSwitch` | On/off toggle |
| `MpTable` | Sortable table |
| `MpModal` | Dialog based on the native `<dialog>` element |
| `MpAlert` | Status and error messages |
| `MpLoader` | Loading spinner |

## Run the demo

Requires the .NET 11 SDK.

```bash
git clone https://github.com/KiranMehra22/morpankh-ui.git
cd morpankh-ui
dotnet run --project Demo
```

## Use it in your app

1. Add a project reference:

   ```bash
   dotnet add <your-app> reference Morpankh/Morpankh.csproj
   ```

2. Add the stylesheet to `index.html`:

   ```html
   <link href="_content/Morpankh/morpankh.css" rel="stylesheet" />
   ```

3. Add the namespace to `_Imports.razor`:

   ```razor
   @using Morpankh
   ```

## Examples

```razor
<EditForm Model="model" OnValidSubmit="Save">
    <DataAnnotationsValidator />
    <MpTextField Label="Name" @bind-Value="model.Name" />
    <MpButton type="submit">Save</MpButton>
</EditForm>

<MpModal Title="Saved" @bind-Open="open">Your changes are saved.</MpModal>
```

```razor
<MpTable Caption="Products" Items="products" Columns="columns" />

@code {
    private List<Product> products = [new("Phone", 500)];

    private readonly MpColumn<Product>[] columns =
    [
        new("Name", p => p.Name),
        new("Price", p => p.Price)
    ];

    record Product(string Name, int Price);
}
```

## Theming

Colours are CSS variables at the top of `morpankh.css`. The theme follows the system setting. To force one, set `data-theme="light"` or `data-theme="dark"` on the `<html>` element.

## Project structure

```
Morpankh/        Component library
Demo/            Blazor WebAssembly demo
Morpankh.slnx    Solution file
```
