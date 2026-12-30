# Koi Club & Pond Visit Planner — Functional & Technical Specification

**Version:** 1.0  
**Date:** 30 December 2026  

---

## 1. Executive Summary

The **Koi Club & Pond Visit Planner** is a web application designed to help Koi and pond clubs connect, plan inter-club pond visits, optimize driving routes between participating members' ponds, coordinate refreshments and meal stops, and enforce strict privacy controls over residential addresses and what3words locations.

---

## 2. User Roles & Permissions

The platform uses a two-tier group permission structure:
1. **Platform-Level Administration (`SiteAdminGroup`):** Independent of club membership; users in this group may or may not belong to any club.
2. **Club-Level Roles (`ClubMembership`):** Users belong to one or more clubs and can hold multiple roles simultaneously (e.g., a `Chairman` can also hold `ClubAdmin` and `Member` roles).

| Role / Group | Scope | Key Capabilities & Permissions |
| :--- | :--- | :--- |
| **Site Administrator** (`SiteAdminGroup`) | Platform-wide | • Add or remove users from `SiteAdminGroup` (preventing removal of the last active Site Admin).<br>• Create new `Club` records with initial profile details and photos.<br>• Assign initial `ClubAdmin` and committee roles (`Chairman`, `ViceChair`, `ClubSecretary`) when onboarding a club. |
| **Club Administrator** (`ClubAdmin`) | Single Club | • Maintain the club's profile (`ClubName`, `Region`, `ClubIntroduction`) and `ClubPhoto` gallery after initial setup.<br>• Add, edit, or remove users in `ClubMembership`.<br>• Assign or revoke committee roles (`Chairman`, `ViceChair`, `ClubSecretary`) and `TripOrganiser` roles. |
| **Committee Roles** (`Chairman`, `ViceChair`, `ClubSecretary`) | Single Club | • Formally represent the club's leadership structure within `ClubMembership`.<br>• Hold standard member privileges (plus any additional administrative or trip planning roles assigned). |
| **Trip Organiser** (`TripOrganiser`) | Single Club | • **As Host:** Create `Trip` itineraries, select ponds, optimize driving routes, set timings and catering stops, monitor host approvals, and toggle `IsScheduleShared` once all stops are approved.<br>• **As Visitor:** View full addresses, postcodes, `ThreeWordAddress`, and `AccessNotes` for shared trips to organize group transport, and circulate approved schedules to club members. |
| **Normal User / Club Member** (`Member`) | Single Club | • Manage personal contact details, UK address, `ThreeWordAddress`, and `DefaultCateringPreference`.<br>• Create and maintain `PondDetails` and `PondPhoto` galleries.<br>• Review and explicitly approve (`HostApproved`) their pond's inclusion on proposed trips.<br>• View privacy-masked schedules for visiting trips and register `TripInterest`. |

---

## 3. Core Functional Requirements

### 3.1 Platform & Club Administration
* **Site Admin Group Management:** Active Site Administrators can add existing users to or remove users from `SiteAdminGroup`. The system must block removing the final administrator so the platform is never left unmanaged.
* **Club Onboarding & Handover:** Site Administrators register new clubs with an initial name, region, introduction, active status, and optional photos, and assign initial `ClubAdmin` and committee members. Ongoing ownership of the club profile and photo gallery then rests with the club's `ClubAdmin`(s).

### 3.2 Member & Pond Profiles
* **Structured UK Addressing & what3words:** Members store their `HouseNumberOrName`, `AddressLine1`, `Postcode`, and `ThreeWordAddress` (e.g., `///filled.count.soap`) to enable accurate rural/driveway navigation and coach drop-offs.
* **Default Hospitality Preferences:** Members set a `DefaultCateringPreference` (`None`, `Refreshments`, or `LunchOrMeal`) on their profile to streamline trip planning.
* **Detailed Pond & Koi Records:** Members can register one or more ponds (`PondDetails`) documenting dimensions, volume, construction type, filtration, heating/aeration, Koi collection details, a sanitized `VisitorSummary`, private `AccessNotes`, and captioned photos (`PondPhoto`).

### 3.3 Inter-Club Trip, Route & Catering Planning
* **Route Calculation & Optimization:** Host `TripOrganiser` users select participating host ponds and use an integrated mapping service (using Postcode and `ThreeWordAddress`) to calculate optimal driving order, distances, and travel durations between stops.
* **Auto-Populated Catering Stops:** When a pond is added to a `Trip`, the `TripStop.CateringType` automatically pre-fills from the owner's `User.DefaultCateringPreference` and can be customized with specific `CateringNotes`.
* **Mandatory Host Approval Gate:** Every `TripStop` starts with `HostApproved = False`. The pond owner must explicitly approve their inclusion for that specific visit date. A `Trip` cannot leave `Draft` status or be shared (`IsScheduleShared = True`) until **100% of scheduled stops have `HostApproved = True`**.

### 3.4 Tiered Schedule Sharing & Privacy Controls
* **Explicit Release by Host Club:** Once all stops are host-approved, the Host `TripOrganiser` toggles `IsScheduleShared = True` to release the schedule to the Visiting Club.
* **Visiting Trip Organiser View (Transport Access):** Receives privileged access to the full route map, street addresses, postcodes, `ThreeWordAddress`, and `AccessNotes` solely to arrange coaches, minibuses, or carpools.
* **Visiting Member View (Privacy-Masked):** When circulated (`CirculatedToMembers`), visiting members see stop order, arrival/departure times, host full names, catering indicators, and sanitized pond summaries/photos—**with all street addresses, postcodes, `ThreeWordAddress`, and `AccessNotes` strictly hidden**.
* **Post-Visit Privacy Lock:** Once a trip moves to `Completed` or `Archived` (or if `IsScheduleShared` is revoked), address and `ThreeWordAddress` visibility for the visiting club is automatically masked.

---

## 4. Non-Functional Requirements

* **Data Privacy & GDPR Compliance:** Residential addresses, postcodes, and what3words locations must be encrypted at rest, excluded from public endpoints, and governed by strict role- and state-based access controls.
* **Audit Logging:** Log all access events when a Visiting `TripOrganiser` views full host address/location details.
* **Image Processing:** Automatically compress, resize, and strip EXIF GPS metadata from uploaded `ClubPhoto` and `PondPhoto` files to protect member location privacy and ensure fast page loads.
* **Mobile Responsiveness:** Schedule, route, and RSVP views must be fully responsive on mobile devices for use on the day of the visit.

---

## 5. Complete Entity Model

### 5.1 Entity Definitions

#### 1. `User`
Stores personal details, residential location, and default hospitality preferences for all individuals on the platform.
* `UserID` *(Primary Key)*
* `FullName`
* `Email`
* `PasswordHash`
* `PhoneNumber`
* `HouseNumberOrName` *(e.g., "42" or "The Old Mill")*
* `AddressLine1` *(Street / Road name)*
* `Postcode`
* `ThreeWordAddress` *(e.g., `///filled.count.soap` — used for exact navigation and coach/car drop-off points)*
* `DefaultCateringPreference` *(Enum: `None`, `Refreshments`, `LunchOrMeal` — pre-fills `TripStop.CateringType`)*

#### 2. `SiteAdminGroup`
Manages platform-wide administrative permissions independently of club memberships.
* `SiteAdminMembershipID` *(Primary Key)*
* `UserID` *(Foreign Key -> `User`)*
* `AddedByUserID` *(Foreign Key -> `User`)*
* `AssignedDate`
* *(Business Rule: Users in this group may or may not hold `ClubMembership` records. At least one user must remain in this group at all times.)*

#### 3. `Club`
Represents a registered Koi/Pond club on the platform.
* `ClubID` *(Primary Key)*
* `ClubName`
* `Region`
* `ClubIntroduction` *(Overview, history, or welcome message for the club)*
* `ActiveStatus` *(Enum: `Active`, `Inactive`)*

#### 4. `ClubPhoto`
Stores optional visual assets representing a club (e.g., logo, banner, or group event photos).
* `ClubPhotoID` *(Primary Key)*
* `ClubID` *(Foreign Key -> `Club`)*
* `ImageURL`
* `Title`
* `Description`
* `IsPrimaryLogo` *(Boolean)*

#### 5. `ClubMembership`
Links a `User` to a `Club` and defines their administrative, committee, or operational roles within that club.
* `MembershipID` *(Primary Key)*
* `UserID` *(Foreign Key -> `User`)*
* `ClubID` *(Foreign Key -> `Club`)*
* `Role` *(Enum: `ClubAdmin`, `TripOrganiser`, `Chairman`, `ViceChair`, `ClubSecretary`, `Member`)*
* *(Business Rule: A single user can hold multiple roles within the same club simultaneously.)*

#### 6. `PondDetails`
Owned by a `User` (`OwnerUserID`), recording comprehensive details about their pond(s) and Koi collection.
* `PondDetailsID` *(Primary Key)*
* `OwnerUserID` *(Foreign Key -> `User`)*
* `PondName` *(e.g., "Main Formal Koi Pond" or "Quarantine Tank")*
* `IntroductionDescription` *(General overview of the pond build, age, and style)*
* `VolumeLitres` *(or Gallons)*
* `Dimensions` *(Length × Width × Depth)*
* `ConstructionType` *(e.g., Fibreglass, Liner, Concrete/Block)*
* `FiltrationDetails` *(e.g., Drum filter, Moving bed, Bakki shower, UV)*
* `HeatingAndAeration` *(e.g., Air source heat pump, bottom drains)*
* `KoiStockSummary` *(Number of Koi, notable varieties, and sizes)*
* `VisitorSummary` *(Sanitized overview shared with visiting clubs on trip schedules)*
* `AccessNotes` *(Private logistics notes for the Host Trip Organiser and Visiting Trip Organiser, e.g., "Side gate access" or "Parking for 3 cars")*

#### 7. `PondPhoto`
Stores photos of a member's pond and Koi, each with a title and detailed description.
* `PhotoID` *(Primary Key)*
* `PondDetailsID` *(Foreign Key -> `PondDetails`)*
* `ImageURL`
* `Title` *(Short heading for the photo)*
* `Description` *(Detailed caption describing the pond view, filtration setup, or specific Koi)*
* `IsCoverPhoto` *(Boolean — designates the main thumbnail photo for the pond)*
* `SortOrder` *(Integer — controls display order in the gallery)*

#### 8. `Trip`
Represents a planned inter-club visit between a Host Club and a Visiting Club.
* `TripID` *(Primary Key)*
* `HostClubID` *(Foreign Key -> `Club`)*
* `VisitingClubID` *(Foreign Key -> `Club`)*
* `CreatedByUserID` *(Foreign Key -> `User` — Host Club's `TripOrganiser`)*
* `Title`
* `VisitDate`
* `Status` *(Enum: `Draft`, `SharedWithGuest`, `CirculatedToMembers`, `Completed`, `Archived`)*
* `IsScheduleShared` *(Boolean — toggled by Host Club's `TripOrganiser` to unlock access for the Visiting Club)*
* `RoutePolyline` *(Encoded map route data)*
* `TotalDistance`
* `EstimatedDuration`
* *(Business Rule: Cannot transition from `Draft` or set `IsScheduleShared = True` unless all associated `TripStop` records have `HostApproved = True`.)*

#### 9. `TripStop`
Represents an ordered pond stop along a `Trip` schedule, including timing, catering details, and host sign-off.
* `StopID` *(Primary Key)*
* `TripID` *(Foreign Key -> `Trip`)*
* `PondDetailsID` *(Foreign Key -> `PondDetails`)*
* `StopOrder` *(Integer: 1, 2, 3...)*
* `ArrivalTime`
* `DepartureTime`
* `CateringType` *(Enum: `None`, `Refreshments`, `LunchOrMeal` — pre-filled from `User.DefaultCateringPreference`, editable by Trip Organiser)*
* `CateringNotes` *(e.g., "Tea, coffee & biscuits provided" or "Buffet lunch")*
* `HostApproved` *(Boolean, default `False` — must be approved by the pond owner for this trip)*
* `HostApprovedDate` *(Timestamp)*

#### 10. `TripInterest`
Tracks visiting club members who express interest in attending a circulated trip.
* `InterestID` *(Primary Key)*
* `TripID` *(Foreign Key -> `Trip`)*
* `UserID` *(Foreign Key -> `User`)*
* `Status` *(Enum: `Interested`, `Confirmed`, `Declined`)*
* `DietaryNotes`

---

### 5.2 Entity Relationship Diagram

```text
[User] 1 ──── 0..1 [SiteAdminGroup]
  │
  ├── 1..* [ClubMembership] * ──── 1 [Club] 1 ──── 0..* [ClubPhoto]
  │                                   │
  │                                   ├── (HostClubID) ──── 0..* [Trip]
  │                                   └── (VisitingClubID) ── 0..* [Trip]
  │                                                                 │
  ├── 0..* [PondDetails] 1 ──── 0..* [PondPhoto]                    ├── 1..* [TripStop] ──── 1 [PondDetails]
  │                                                                 │
  └── 0..* [TripInterest] * ────────────────────────────────────────┘
```

---

## 6. User Stories

### Epic 1: Platform & Club Administration (`SiteAdminGroup`)
* **US-1.1 (Manage Site Admin Group):** As a **Site Administrator**, I want to add users to and remove users from the `SiteAdminGroup` (whether or not they belong to a club), while preventing the removal of the final administrator, so platform governance remains secure.
* **US-1.2 (Onboard New Club):** As a **Site Administrator**, I want to create a new `Club` profile with its initial name, region, introduction, active status, and optional club photos (`ClubPhoto`), so the club is officially established on the platform.
* **US-1.3 (Assign Initial Club Admin & Committee Roles):** As a **Site Administrator**, I want to assign initial members to a club's `ClubMembership` with administrative (`ClubAdmin`) and committee roles (`Chairman`, `ViceChair`, `ClubSecretary`), so the club has its leadership structure in place from day one.

### Epic 2: Club Profile, Membership & Role Management (`ClubAdmin`)
* **US-2.1 (Manage Club Roster & Committee):** As a **Club Administrator**, I want to add, edit, and remove users in my club's `ClubMembership` and assign committee roles (`Chairman`, `ViceChair`, `ClubSecretary`, `Member`), so our club records stay up to date.
* **US-2.2 (Assign Trip Organisers):** As a **Club Administrator**, I want to assign the `TripOrganiser` role to one or more members of my club, so they can plan and coordinate inter-club pond visits.
* **US-2.3 (Manage Club Profile & Photos):** As a **Club Administrator**, I want to update my club's `ClubName`, `Region`, and `ClubIntroduction`, as well as upload, edit, and remove `ClubPhoto` images (including setting the primary logo), so our club can independently maintain its own profile after initial setup by a Site Administrator.

### Epic 3: Member Profiles, Pond Details & Host Approval (`Member`)
* **US-3.1 (Manage Address & Catering Preference):** As a **Club Member**, I want to record my contact details, full UK address (`HouseNumberOrName`, `AddressLine1`, `Postcode`), `ThreeWordAddress`, and my `DefaultCateringPreference` (`None`, `Refreshments`, `LunchOrMeal`), so my location and hospitality availability are ready for trip planning.
* **US-3.2 (Record Pond & Koi Details):** As a **Club Member**, I want to create and update `PondDetails` (including dimensions, volume, construction, filtration, heating/aeration, Koi stock summary, a sanitized `VisitorSummary`, and private `AccessNotes`), so my pond setup is accurately documented.
* **US-3.3 (Upload Pond Photos with Descriptions):** As a **Club Member**, I want to upload multiple `PondPhoto` images for my pond—each with a title, detailed description, sort order, and cover photo flag—so visitors can preview my pond and Koi.
* **US-3.4 (Approve Trip Stop Inclusion):** As a **Host Club Member**, I want to review any proposed `TripStop` featuring my pond (including date, arrival/departure times, and catering details) and explicitly set `HostApproved = True`, so my pond cannot be shared with a visiting club without my consent.

### Epic 4: Trip, Route & Catering Planning (`Host TripOrganiser`)
* **US-4.1 (Create Inter-Club Trip):** As a **Host Trip Organiser**, I want to create a `Trip` in `Draft` status linking my Host Club with a Visiting Club for a specific date, so I can begin planning the itinerary.
* **US-4.2 (Build & Optimize Route):** As a **Host Trip Organiser**, I want to select member ponds (`PondDetails`), calculate an optimal driving route using their postcodes and `ThreeWordAddress`, and arrange the ordered `TripStop` timings, so travel between ponds is efficient.
* **US-4.3 (Auto-Populate & Edit Catering Stops):** As a **Host Trip Organiser**, I want each `TripStop` to automatically pre-fill `CateringType` from the pond owner's `DefaultCateringPreference` (while allowing me to adjust it and add `CateringNotes`), so refreshment and lunch stops are quick to plan.
* **US-4.4 (Monitor Host Approvals):** As a **Host Trip Organiser**, I want to see which stops on a draft trip are still awaiting `HostApproved` confirmation, so I can follow up with members before finalizing the schedule.

### Epic 5: Secure Schedule Sharing, Transport & Circulation (`TripOrganiser` & `Visiting Member`)
* **US-5.1 (Enforce Host Approval Gate & Share Schedule):** As a **Host Trip Organiser**, I want the system to block moving a `Trip` out of `Draft` or toggling `IsScheduleShared = True` until **every `TripStop` is `HostApproved`**, ensuring full host consent before releasing the schedule to the visiting club.
* **US-5.2 (Access Route & Addresses for Transport):** As a **Visiting Trip Organiser**, once a trip is shared (`IsScheduleShared = True`), I want to view the planned route, full street addresses, postcodes, `ThreeWordAddress`, and `AccessNotes` for each stop, so I can book coaches, minibuses, or coordinate drivers.
* **US-5.3 (Circulate Schedule to Visiting Members):** As a **Visiting Trip Organiser**, I want to change the trip status to `CirculatedToMembers` so my club members can view the approved itinerary and register their interest.
* **US-5.4 (View Privacy-Masked Schedule & Express Interest):** As a **Visiting Club Member**, I want to view the circulated schedule—seeing stop order, timings, host full names, catering stops, and sanitized pond summaries/photos, **without seeing private addresses, postcodes, or `ThreeWordAddress`**—and submit a `TripInterest` response with any dietary notes.
* **US-5.5 (Post-Visit Privacy Lock):** As a **Host Trip Organiser**, I want the system to automatically mask address and `ThreeWordAddress` details from the visiting club once the trip moves to `Completed` or `Archived` (or when `IsScheduleShared` is revoked), protecting member privacy after the visit.
