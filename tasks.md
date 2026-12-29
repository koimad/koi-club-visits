# Koi Club Visits tasks: Create Base Website Template, Landing Page, and Auth Stubs

## Context & Design System
- **Site Name:** Koi Club Visits
- **Domain/Purpose:** A platform for koi enthusiasts and clubs to organize and discover visits to other clubs' ponds.
- **Color Theme (Go Sanke Koi Palette):**
  - **Primary Background / Base:** Crisp Shiroji White (`#FFFFFF` / `#F8F9FA`)
  - **Primary Accent / Brand:** Beni Vermilion Red (`#D9381E` or `#C81D25`)
  - **Text & Contrast Accents:** Sumi Charcoal Black (`#1A1A1A` / `#2B2B2B`)
  - **Subtle Borders / Neutral UI:** Soft Stone Gray (`#E5E7EB`)

## Tasks to Complete

### 1. Global Layout Template
- [ ] Create a reusable base layout component/template applied across all pages.
- [ ] Add a top header displaying the site title **"Koi Club Visits"** (styled with Go Sanke accents and linking back to the home page).
- [ ] Build a top navigation bar below or alongside the title.
- [ ] Implement conditional navigation logic for unauthenticated users (default state for now) showing only two links:
  - **Login** (navigates to `/login`)
  - **Register Club** (navigates to `/register`)

### 2. Main Landing Page (`/`)
- [ ] Wrap the landing page in the new global layout template.
- [ ] Design a clean, professional hero section and overview that communicates the site's purpose: connecting koi clubs and members to schedule and visit other clubs' ponds.
- [ ] Apply the Go Sanke color palette consistently across typography, buttons, cards, and call-to-action elements (e.g., a prominent "Register Your Club" CTA button in Beni Red).
- [ ] Ensure responsive layout support for both desktop and mobile viewports.

### 3. Placeholder Authentication Pages
- [ ] **Login Page (`/login`):**
  - Create the route/page using the global layout template.
  - Leave the main content area blank except for a clear page heading/title: **"Login"**.
- [ ] **Club Registration Page (`/register`):**
  - Create the route/page using the global layout template.
  - Leave the main content area blank except for a clear page heading/title: **"Register New Club"**.

## Acceptance Criteria
- All three routes (`/`, `/login`, `/register`) render with the shared header and top navigation bar.
- Clicking "Login" and "Register Club" navigates cleanly between pages without page errors.
- The color scheme clearly reflects Go Sanke koi colors (white, vermilion red, and charcoal black) with accessible contrast ratios.
