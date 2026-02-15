# Topics 8: Partial Views & Reusable Components

[← Previous: Passing Data to Views](./07-passing-data.md) | [Back to Index](./README.md) |

---

## What Are Partial Views?

Partial views are reusable chunks of Razor markup. Instead of copying the same HTML into 10 different views, you extract it into a partial and reference it wherever needed.

They live in `Views/Shared/` (available everywhere) or in a specific controller's view folder (scoped to that controller).

## Real Example: Notification Alerts

The `_Notification.cshtml` partial renders TempData-based success and error alerts:

```html
@if (TempData["Success"] != null)
{
    <div class="alert alert-success alert-dismissible fade show" role="alert">
        <i class="bi bi-check-circle"></i> @TempData["Success"]
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    </div>
}
@if (TempData["Error"] != null)
{
    <div class="alert alert-danger alert-dismissible fade show" role="alert">
        <i class="bi bi-exclamation-circle"></i> @TempData["Error"]
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    </div>
}
```

See: `../Views/Shared/_Notification.cshtml`

Any view that needs to show flash messages just includes this partial. One place to maintain, used everywhere.

## Real Example: Confirm Delete Modal

The `_ConfirmDeleteModal.cshtml` partial provides a reusable Bootstrap modal for delete confirmations:

```html
<div class="modal fade confirm-modal" id="confirmDeleteModal" tabindex="-1">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title">
                    <i class="bi bi-exclamation-triangle"></i> Confirm Delete
                </h5>
                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
            </div>
            <div class="modal-body">
                <p>Are you sure you want to delete <strong id="deleteItemName"></strong>?</p>
                <p class="text-muted small">This action cannot be undone.</p>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                <button type="button" class="btn btn-danger" id="confirmDeleteBtn">
                    <i class="bi bi-trash"></i> Delete
                </button>
            </div>
        </div>
    </div>
</div>
```

See: `../Views/Shared/_ConfirmDeleteModal.cshtml`

## How to Render Partial Views

There are two main ways:

### Tag Helper (preferred)
```html
<partial name="_Notification" />
<partial name="~/Views/Shared/_ConfirmDeleteModal.cshtml" />
```

### Html Helper
```html
@await Html.PartialAsync("~/Views/Shared/_ConfirmDeleteModal.cshtml")
```

Both work. The tag helper syntax is cleaner and more HTML-like.

## Real Usage in the Project

The Category Management page includes the delete modal partial:

```html
@{
    ViewData["Title"] = "Categories";
}

<div class="page-header d-flex justify-content-between align-items-center">
    <h1><i class="bi bi-tags"></i> Categories</h1>
    <a asp-action="Create" class="btn btn-primary"><i class="bi bi-plus-lg"></i> Add Category</a>
</div>
<div class="data-table">
    <table class="table table-hover">
        <thead><tr><th>Name</th><th>Description</th><th>Sort Order</th><th>Active</th><th>Actions</th></tr></thead>
        <tbody id="categoryList"></tbody>
    </table>
</div>

@await Html.PartialAsync("~/Views/Shared/_ConfirmDeleteModal.cshtml")
```

See: `../Areas/Backoffice/Views/CategoryManagement/Index.cshtml`

The JavaScript on that page populates `#deleteItemName` and shows the modal. The partial provides the HTML structure, the page provides the behavior. Clean separation.

## Passing Models to Partials

You can pass data to a partial view:

```html
<!-- Pass a model -->
<partial name="_ProductCard" model="@product" />

<!-- Pass via ViewData -->
<partial name="_Notification" view-data="@ViewData" />
```

For strongly-typed partials, declare `@model` at the top of the partial just like a regular view:

```html
@model ProductDto
<div class="card">
    <h5>@Model.Name</h5>
    <p>$@Model.Price.ToString("N2")</p>
</div>
```

## Why Use Partial Views?

- **DRY** -- Don't repeat yourself. Write the delete modal once, use it on every management page.
- **Maintainability** -- Fix a bug in one place, it's fixed everywhere.
- **Readability** -- A view that says `<partial name="_Notification" />` is easier to scan than 15 lines of alert HTML inline.
- **Team collaboration** -- Different developers can work on different partials without merge conflicts.

## Naming Convention

Partial views start with an underscore by convention: `_Notification.cshtml`, `_ConfirmDeleteModal.cshtml`, `_Layout.cshtml`. This makes them easy to spot in the file list and signals that they're not standalone pages.

---

[← Previous: Passing Data to Views](./07-passing-data.md) | [Back to Index](./README.md) |
