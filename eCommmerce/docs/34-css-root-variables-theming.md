[← Previous: Logging Best Practices](./33-logging-best-practices.md) | [Back to Index](./README.md) | [Next: AutoMapper →](./35-automapper.md)

---

# Topics 34 — CSS Root Variables & Theming

When you have a project with multiple pages and areas (Storefront, Backoffice), keeping colors, spacing, and sizing consistent can get messy fast. CSS custom properties (variables) solve this — you define values once and reference them everywhere.

---

## What Are CSS Variables?

CSS variables are defined with `--` prefix inside a selector (usually `:root` so they are global). You then use `var(--name)` to reference them.

```css
:root {
    --primary-color: #3f51b5;
    --spacing-md: 16px;
}

.navbar {
    background: var(--primary-color);
    padding: var(--spacing-md);
}
```

Change `--primary-color` in one place and every element using it updates automatically.

---

## How We Set This Up

> See: `../wwwroot/css/site.css`

Our `site.css` starts with a full `:root` block that defines the entire theme:

```css
:root {
    /* Colors */
    --primary-color: #3f51b5;
    --primary-dark: #303f9f;
    --primary-light: #c5cae9;
    --success: #4caf50;
    --warning: #ff9800;
    --error: #f44336;
    --info: #2196f3;
    --text-primary: #212121;
    --text-secondary: #757575;
    --background: #f5f5f5;
    --surface: #ffffff;
    --border-color: #e0e0e0;

    /* Layout */
    --navbar-height: 64px;
    --sidebar-width: 260px;

    /* Border radius */
    --border-radius-sm: 4px;
    --border-radius-md: 8px;
    --border-radius-lg: 12px;

    /* Spacing */
    --spacing-xs: 4px;
    --spacing-sm: 8px;
    --spacing-md: 16px;
    --spacing-lg: 24px;
    --spacing-xl: 32px;

    /* Shadows */
    --shadow-sm: 0 1px 3px rgba(0,0,0,0.12);
    --shadow-md: 0 4px 6px rgba(0,0,0,0.1);
    --shadow-lg: 0 10px 20px rgba(0,0,0,0.15);

    /* Status colors for order workflow */
    --status-pending: #ff9800;
    --status-verified: #2196f3;
    --status-approved: #4caf50;
    --status-rejected: #f44336;
    --status-completed: #9c27b0;
}
```

Everything in the project references these variables — not hardcoded hex values.

---

## Overriding Bootstrap with Variables

Bootstrap 5 uses its own CSS variables like `--bs-primary`, `--bs-secondary`. You can override them to match your theme:

```css
.btn-primary {
    background: var(--primary-color);
    border-color: var(--primary-color);
}
.btn-primary:hover {
    background: var(--primary-dark);
    border-color: var(--primary-dark);
}
```

> See how `site.css` overrides `.btn-primary`, `.btn-success`, `.btn-warning`, `.btn-danger` to use our variables instead of Bootstrap defaults.

This way, if you ever change your brand color, you update one line in `:root` and all buttons, navbars, badges, and cards update together.

---

## Consistent Spacing

Instead of writing `padding: 16px` or `margin: 24px` everywhere, use the spacing variables:

```css
.page-header {
    margin-bottom: var(--spacing-lg);    /* 24px */
    padding-bottom: var(--spacing-md);   /* 16px */
}
```

This keeps spacing consistent across your whole application. When you want to tighten things up, change `--spacing-lg` from `24px` to `20px` and it applies everywhere.

---

## Multiple CSS Files Using the Same Variables

> See: `../wwwroot/css/storefront.css` and `../wwwroot/css/backoffice.css`

Both the Storefront and Backoffice CSS files reference the same `:root` variables from `site.css`:

```css
/* storefront.css */
.product-card .product-price {
    color: var(--primary-color);
}

/* backoffice.css */
.sidebar .nav-link.active {
    color: var(--primary-color);
    border-left-color: var(--primary-color);
}
```

One theme controls both areas.

---

## Status Colors for Workflow

We also define status-specific colors that map to our order workflow:

```css
.badge-pending   { background: var(--status-pending); }
.badge-verified  { background: var(--status-verified); }
.badge-approved  { background: var(--status-approved); }
.badge-rejected  { background: var(--status-rejected); }
.badge-completed { background: var(--status-completed); }
```

This makes it trivial to add a new status — just add a new `--status-xxx` variable and a badge class.

---

## Dark Mode (Approach)

If you wanted to add dark mode, you can override the variables under a class or media query:

```css
@media (prefers-color-scheme: dark) {
    :root {
        --background: #121212;
        --surface: #1e1e1e;
        --text-primary: #e0e0e0;
        --text-secondary: #a0a0a0;
        --border-color: #333333;
    }
}
```

Because everything references the variables, flipping to dark mode is just swapping values — no need to touch individual components.

---

## Key Takeaway

Define your design system in `:root` variables: colors, spacing, border radius, shadows. Reference them everywhere. This gives you one place to control the look and feel of the entire application.

---

[← Previous: Logging Best Practices](./33-logging-best-practices.md) | [Back to Index](./README.md) | [Next: AutoMapper →](./35-automapper.md)
