# CRM for Education Agency - Implementation Plan

## Project Overview
A modern web-based CRM system to help Ukrainian students enroll in Slovak universities, replacing chaotic Excel spreadsheets with a structured, user-friendly interface.

## Key Design Principles

### Phone Number Management - Context-Based Approach
**Important:** Slovak phone numbers are managed within the **student context**, not as a separate main navigation item.

**For Curators (Daily Workflow):**
- Phone numbers are assigned/managed directly in the student profile
- Access via "Slovak phone number" tab in Student Detail page
- Modal-based assignment from available pool
- No need to navigate to a separate page

**For Admins (Inventory Management):**
- Phone numbers registry accessible via Settings → "Phone Numbers Registry"
- Bulk management, import, and overview
- Not part of daily curator navigation

**Benefits:**
- Simplified curator workflow - everything student-related in one place
- Prevents accidental loss of phone numbers
- Cleaner main navigation
- Context-aware phone number assignment

---

## Tech Stack

### Core
- **React 18** - UI framework
- **TypeScript** - Type safety
- **Vite** - Build tool & dev server

### State Management
- **Zustand** or **React Context + useReducer** - Global state
- **React Query (TanStack Query)** - Server state & caching (prepared for future API)

### Routing
- **React Router v6** - Client-side routing

### UI & Styling
- **Tailwind CSS** - Utility-first styling
- **Headless UI** or **Radix UI** - Accessible component primitives
- **Lucide React** - Icon library
- **React Hook Form** - Form management
- **Zod** - Schema validation

### Charts & Visualization
- **Recharts** or **Chart.js** - Dashboard charts

### Date Management
- **date-fns** - Date utilities

### Development
- **ESLint** - Linting
- **Prettier** - Code formatting

---

## Project Structure

```
studim/
├── public/
├── src/
│   ├── assets/              # Images, fonts
│   ├── components/          # Reusable components
│   │   ├── ui/             # Base UI components
│   │   │   ├── Button.tsx
│   │   │   ├── Card.tsx
│   │   │   ├── Badge.tsx
│   │   │   ├── Input.tsx
│   │   │   ├── Select.tsx
│   │   │   ├── Table.tsx
│   │   │   ├── Modal.tsx
│   │   │   ├── Tabs.tsx
│   │   │   └── ...
│   │   ├── layout/         # Layout components
│   │   │   ├── Sidebar.tsx
│   │   │   ├── TopBar.tsx
│   │   │   ├── MainLayout.tsx
│   │   │   └── PageHeader.tsx
│   │   ├── dashboard/      # Dashboard-specific components
│   │   ├── students/       # Student-related components
│   │   ├── documents/      # Document components
│   │   ├── visits/         # Visit components
│   │   └── phones/         # Phone number components (used in student profile)
│   ├── pages/              # Page components
│   │   ├── Dashboard.tsx
│   │   ├── StudentList.tsx
│   │   ├── StudentDetail.tsx
│   │   ├── ExpiringDocuments.tsx
│   │   ├── Visits.tsx
│   │   └── Settings.tsx    # Admin settings (includes Phone Numbers Registry)
│   ├── hooks/              # Custom hooks
│   │   ├── useStudents.ts
│   │   ├── useDocuments.ts
│   │   ├── useVisits.ts
│   │   └── usePhoneNumbers.ts
│   ├── store/              # State management
│   │   ├── studentsStore.ts
│   │   ├── documentsStore.ts
│   │   └── ...
│   ├── types/              # TypeScript types
│   │   ├── student.ts
│   │   ├── document.ts
│   │   ├── visit.ts
│   │   └── phoneNumber.ts
│   ├── utils/              # Utility functions
│   │   ├── dateHelpers.ts
│   │   ├── formatters.ts
│   │   └── validators.ts
│   ├── data/               # Mock data
│   │   └── mockData.ts
│   ├── constants/          # Constants & enums
│   │   ├── stages.ts
│   │   ├── documentTypes.ts
│   │   └── cities.ts
│   ├── App.tsx
│   ├── main.tsx
│   └── index.css
├── package.json
├── tsconfig.json
├── vite.config.ts
├── tailwind.config.js
└── README.md
```

---

## Implementation Phases

## PHASE 1: Foundation & Setup (Days 1-2)

### 1.1 Project Initialization
```bash
npm create vite@latest studim -- --template react-ts
cd studim
npm install
```

### 1.2 Install Dependencies
```bash
# Core dependencies
npm install react-router-dom zustand @tanstack/react-query

# UI & Styling
npm install tailwindcss postcss autoprefixer
npm install @headlessui/react @heroicons/react lucide-react
npm install clsx tailwind-merge

# Forms & Validation
npm install react-hook-form zod @hookform/resolvers

# Charts
npm install recharts

# Date utilities
npm install date-fns

# Development
npm install -D @types/node eslint prettier eslint-config-prettier
```

### 1.3 Configure Tailwind CSS
- Initialize Tailwind
- Set up custom color palette
- Define spacing, typography, and shadow utilities

### 1.4 Define Design System Constants
**Colors:**
```typescript
// Neutral palette
neutral-50 to neutral-900

// Primary accent (blue)
primary-50 to primary-900

// Status colors
success: green-500
warning: yellow-500
error: red-500
info: blue-500

// Stage-specific colors (can map to primary shades)
```

**Typography:**
- Font family: Inter or Work Sans
- Sizes: text-xs, text-sm, text-base, text-lg, text-xl, text-2xl, text-3xl
- Weights: 400 (normal), 500 (medium), 600 (semibold), 700 (bold)

**Spacing:**
- Follow 4px base grid
- Common: 2, 4, 6, 8, 12, 16, 20, 24, 32, 40, 48, 64

---

## PHASE 2: Data Models & Types (Day 2)

### 2.1 Define TypeScript Interfaces

**Student Stages Enum:**
```typescript
enum StudentStage {
  APPLICATION = 'application',
  CONTRACT_PAYMENT = 'contract_payment',
  UNIVERSITY_ADMISSION = 'university_admission',
  NOSTRIFICATION = 'nostrification',
  RESIDENCE_PERMIT = 'residence_permit',
  ARRIVED_STUDYING = 'arrived_studying'
}
```

**Student Interface:**
```typescript
interface Student {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  parentsName?: string;
  parentsPhone?: string;
  currentStage: StudentStage;
  curatorId: string;
  city?: string;
  university?: string;
  studyProgram?: string;
  createdAt: Date;
  updatedAt: Date;
  
  // Relations
  documents?: Document[];
  visits?: Visit[];
  phoneNumberId?: string;
  residence?: Residence;
  stages?: StageProgress[];
  payments?: Payment[];
}
```

**Document Interface:**
```typescript
enum DocumentType {
  STUDENT_CONFIRMATION = 'student_confirmation',
  CRIMINAL_RECORD = 'criminal_record',
  INSURANCE = 'insurance',
  RESIDENCE_CARD = 'residence_card',
  // ... more types
}

enum DocumentStatus {
  PLANNED = 'planned',
  IN_PROCESS = 'in_process',
  SUBMITTED = 'submitted',
  ACCEPTED = 'accepted',
  REJECTED = 'rejected'
}

interface Document {
  id: string;
  studentId: string;
  type: DocumentType;
  status: DocumentStatus;
  issueDate?: Date;
  expiryDate?: Date;
  notes?: string;
  createdAt: Date;
  updatedAt: Date;
}
```

**Visit Interface:**
```typescript
enum VisitType {
  POLICE = 'police',
  MEDICAL = 'medical'
}

enum VisitStatus {
  BOOKED = 'booked',
  VISITED = 'visited',
  WAITING_FOR_CARD = 'waiting_for_card',
  CARD_RECEIVED = 'card_received',
  CANCELED = 'canceled',
  PASSED = 'passed',
  FAILED = 'failed'
}

interface Visit {
  id: string;
  studentId: string;
  type: VisitType;
  dateTime: Date;
  city: string;
  place?: string;
  pinCode?: string;
  status: VisitStatus;
  notes?: string;
  createdAt: Date;
  updatedAt: Date;
}
```

**Phone Number Interface:**
```typescript
enum PhoneStatus {
  IN_STOCK = 'in_stock',
  ASSIGNED = 'assigned',
  LOST = 'lost',
  BLOCKED = 'blocked',
  INACTIVE = 'inactive'
}

enum PhoneType {
  PREPAID = 'prepaid',
  CONTRACT = 'contract'
}

interface PhoneNumber {
  id: string;
  number: string;
  operator: string;
  type: PhoneType;
  status: PhoneStatus;
  studentId?: string;
  activatedOn?: Date;
  deactivatedOn?: Date;
  pin?: string;
  puk?: string;
  notes?: string;
  createdAt: Date;
  updatedAt: Date;
}
```

**Other Interfaces:**
```typescript
interface StageProgress {
  stage: StudentStage;
  status: 'not_started' | 'in_progress' | 'completed';
  startedAt?: Date;
  completedAt?: Date;
  notes?: string;
}

interface Residence {
  address: string;
  city: string;
  dormName?: string;
  validFrom?: Date;
  validTo?: Date;
}

interface Payment {
  id: string;
  studentId: string;
  service: string;
  amount: number;
  currency: string;
  status: 'invoice_sent' | 'partially_paid' | 'paid' | 'debt';
  paidOn?: Date;
  notes?: string;
}

interface Curator {
  id: string;
  name: string;
  email: string;
  avatar?: string;
}
```

### 2.2 Create Mock Data
Generate realistic mock data for:
- 50-100 students across different stages
- Documents with various expiry dates
- Upcoming and past visits
- 20-30 phone numbers in different statuses
- 5-10 curators

---

## PHASE 3: Design System & Base Components (Days 3-4)

### 3.1 Base UI Components

**Button Component:**
```typescript
// Variants: primary, secondary, outline, ghost, danger
// Sizes: sm, md, lg
// States: default, hover, active, disabled, loading
```

**Card Component:**
```typescript
// With optional header, body, footer
// Variants: default, bordered, elevated
```

**Badge/Pill Component:**
```typescript
// For status indicators
// Variants: success, warning, error, info, neutral
// Sizes: sm, md, lg
```

**Input Components:**
- Text input
- Select/Dropdown
- Date picker
- Search input with icon
- Textarea

**Table Component:**
```typescript
// Sortable columns
// Hover states
// Pagination
// Empty states
// Loading states
```

**Modal/Dialog:**
- Overlay with backdrop
- Close button
- Header, body, footer sections
- Sizes: sm, md, lg, xl, full

**Tabs Component:**
- Horizontal tabs
- Active indicator
- Support for icons

**Empty State Component:**
- Icon
- Title
- Description
- Optional action button

**Loading States:**
- Spinner
- Skeleton loaders for tables, cards

### 3.2 Layout Components

**Sidebar:**
```typescript
// Navigation items with icons
// Active state highlighting
// Collapsible (optional for future)
// User profile section at bottom

Menu items:
- Dashboard
- Students
- Expiring Documents
- Visits
- Settings (placeholder with optional Admin → Phone Numbers Registry for admins)
```

**TopBar:**
```typescript
// Search bar (global search placeholder)
// User profile dropdown
// Breadcrumbs (optional)
```

**MainLayout:**
```typescript
// Combines Sidebar + TopBar + main content area
// Responsive grid/flexbox
```

**PageHeader:**
```typescript
// Page title
// Action buttons (e.g., "Add student")
// Breadcrumbs (optional)
```

### 3.3 Utility Functions
- Date formatters (e.g., "2 days left", "Expires on Dec 15, 2025")
- Status color mappers
- Currency formatters
- Phone number formatters

---

## PHASE 4: Routing & Navigation (Day 4)

### 4.1 Set Up React Router
```typescript
const routes = [
  { path: '/', element: <Dashboard /> },
  { path: '/students', element: <StudentList /> },
  { path: '/students/:id', element: <StudentDetail /> },
  { path: '/documents/expiring', element: <ExpiringDocuments /> },
  { path: '/visits', element: <Visits /> },
  { path: '/settings', element: <Settings /> }, // Admin access to phone numbers registry
]
```

### 4.2 Navigation State
- Active route highlighting in sidebar
- Breadcrumb generation

---

## PHASE 5: Dashboard Page (Days 5-6)

### 5.1 Stats Cards
Create 4-6 stat cards at the top:
- Total students (count)
- Students by stage (breakdown)
- Documents expiring in 30 days (count with warning icon)
- Upcoming visits this week (count)

**Component Structure:**
```typescript
<StatCard 
  title="Total Students"
  value={247}
  icon={<UsersIcon />}
  trend="+12 this month"
/>
```

### 5.2 Charts
**Students by Stage Chart:**
- Horizontal bar chart or donut chart
- Show count for each stage with colors
- Use Recharts

### 5.3 Expiring Documents Table
**Columns:**
- Student name (link to profile)
- Document type
- Expires on
- Days left (color-coded: red < 7 days, yellow < 30 days)
- Curator

**Features:**
- Sort by days left
- Click student name → go to student detail
- Show top 10, with "View all" button

### 5.4 Upcoming Visits Widget
**Columns:**
- Date & time
- Type (Police/Medical) with icon
- City
- Student
- Curator
- Status badge

**Features:**
- Show next 5-10 visits
- "View all visits" button

---

## PHASE 6: Student List Page (Days 6-7)

### 6.1 Page Header
- Title: "Students"
- Primary button: "+ Add Student"

### 6.2 Filters Bar
**Filter components:**
- Stage dropdown (multiselect with chips)
- Curator dropdown
- City dropdown
- Search input (name, email, phone)

**Implementation:**
- Use controlled components
- Update URL params on filter change
- Clear filters button

### 6.3 Student Table
**Columns:**
1. Student name (avatar + full name)
2. Stage (colored pill badge)
3. Curator (name, optional avatar)
4. City / University (two lines or separated)
5. Expiring docs (warning icon + count if any)
6. Has phone? (phone icon or checkmark)
7. Actions (eye icon → view profile)

**Features:**
- Sortable columns
- Row hover state
- Click row → navigate to student detail
- Pagination (20 per page)
- Loading state with skeletons
- Empty state if no results

### 6.4 Add Student Modal
Form fields:
- First name, Last name
- Email, Phone
- Parents name, Parents phone
- City, University, Study program
- Assign curator (dropdown)
- Initial stage (dropdown, default: Application)

**Validation:**
- Required fields
- Email format
- Phone format

---

## PHASE 7: Student Detail Page - Core (Days 7-8)

### 7.1 Header Card
Large card at top with:
- Student avatar placeholder
- Full name (large text)
- Contact info (phone, email) with icons
- Parents contacts (collapsible or always visible)
- City, University, Study program
- Curator (avatar + name)
- Current stage (large colored pill)

**Quick action buttons:**
- Edit student
- Add document
- Add visit
- Assign phone number

### 7.2 Tab Navigation
Implement tabs below header:
1. Overview
2. Documents
3. Residence & Visits
4. Slovak Phone Number
5. Payments (optional for now)

**Active tab highlighting**

---

## PHASE 8: Student Detail - Overview Tab (Day 8)

### 8.1 Stage Timeline/Stepper
Visual representation of student journey:

```
Application → Contract & Payment → University Admission → 
Nostrification → Residence Permit → Arrived & Studying
```

**For each stage:**
- Status icon: ✓ (completed), ⟳ (in progress), ○ (not started)
- Stage name
- Date started / completed
- Small note/comment

**Implementation:**
- Horizontal stepper component
- Color coding based on status
- Clickable to expand details (optional)

### 8.2 Quick Info Cards
Below timeline, show 2-3 small cards:

**Card 1: Expiring Documents Alert**
- "2 documents expiring soon"
- List top 2 with days left
- Link to Documents tab

**Card 2: Next Visit**
- Date & time
- Type (Police/Medical)
- City
- Link to Visits tab

**Card 3: Assigned Phone**
- Phone number
- Status
- Link to Phone tab

---

## PHASE 9: Student Detail - Documents Tab (Day 9)

### 9.1 Documents Table
**Header:**
- "+ Add Document" button

**Columns:**
1. Document type (with icon)
2. Status (pill badge)
3. Issue date
4. Expiry date
5. Days left (color-coded, calculate dynamically)
6. Notes (truncated)
7. Actions (edit, delete icons)

**Features:**
- Sort by expiry date
- Filter by status
- Color-code rows if expiring soon
- Empty state: "No documents yet. Add your first document."

### 9.2 Add/Edit Document Modal
Form fields:
- Document type (dropdown)
- Status (dropdown)
- Issue date (date picker)
- Expiry date (date picker, optional)
- Notes (textarea)

**Validation:**
- Expiry date must be after issue date
- Required: type, status

---

## PHASE 10: Student Detail - Residence & Visits Tab (Day 9-10)

### 10.1 Residence Section
Card showing:
- Current address
- City
- Dorm name
- Valid from / to dates
- Edit button

### 10.2 Police Visits Section
**Table columns:**
- Date & time
- City
- PIN code (masked, show on click)
- Status (dropdown or badge)
- Notes
- Actions (edit, delete)

**"+ Add Police Visit" button**

### 10.3 Medical Checks Section
**Table columns:**
- Date & time
- Place
- Status (badge)
- Notes
- Actions (edit, delete)

**"+ Add Medical Check" button**

---

## PHASE 11: Student Detail - Phone Number Tab (Day 10)

**IMPORTANT:** Phone numbers are now managed in the context of the student, not as a separate main page.

### 11.1 Empty State
If no phone assigned:
- Icon (phone with slash or empty phone)
- Title: "No Slovak phone number assigned yet"
- Explanatory text: "Assign a SIM card from the available pool so this student's number is not lost."
- Primary button: "Assign phone number"

### 11.2 Assign Phone Modal
When clicking "Assign phone number", open a modal dialog:
- Modal title: "Assign Slovak phone number"
- Content: Table or list of available numbers (status = "In stock")
- Columns: Phone number, Operator, Type (Prepaid/Contract), Notes
- Actions: "Cancel" and "Assign" buttons
- After assigning, close modal and show the assigned phone card

### 11.3 Assigned Phone Card
If phone assigned, show card:
- Phone number (large, formatted)
- Status badge (Assigned / Active / Lost / Blocked / Inactive)
- Operator logo or name
- Type (Prepaid/Contract)
- Activated on / Deactivated on
- PIN / PUK (masked values, click to reveal)
- Notes (optional textarea or readonly field)
- Actions: 
  - "Change number" → opens same modal as assign, with current number highlighted
  - Optional: "Mark as lost" or status dropdown to change status

---

## PHASE 12: Expiring Documents Page (Day 11)

### 12.1 Page Header
- Title: "Expiring Documents"
- Optional: Export button (for future)

### 12.2 Filters
- Date range: "Expires within X days" (7, 30, 60, 90, custom)
- Curator dropdown
- Document type dropdown

### 12.3 Table
**Columns:**
1. Student name (link to profile)
2. Curator
3. Document type
4. Issue date
5. Expiry date
6. Days left (color-coded)
7. Status
8. Actions (view student profile)

**Features:**
- Default sort: Days left (ascending)
- Color-code rows: red if < 7 days, yellow if < 30 days
- Pagination
- Export to CSV (future)

---

## PHASE 13: Visits Page (Day 11-12)

### 13.1 Page Header
- Title: "Visits"
- "+ Add Visit" button

### 13.2 Filters
- Type: All / Police / Medical
- City dropdown
- Date range (from - to)
- Status dropdown

### 13.3 Table
**Columns:**
1. Date & time
2. Type (icon + label)
3. City
4. Student (link to profile)
5. Curator
6. Status (badge)
7. Notes (truncated)
8. Actions (edit, delete)

**Features:**
- Default sort: Date ascending (upcoming first)
- Calendar view (optional for future)
- Click student → navigate to student detail

---

## PHASE 14: Phone Numbers Registry - Admin Only (Day 12-13)

**IMPORTANT:** This is NO LONGER a main sidebar navigation item. This is accessible only through Settings or an Admin section.

### 14.1 Access
- Located in: Settings → "Phone Numbers Registry" 
- Or: Admin section (if you have admin-specific navigation)
- This is for administrators to manage the phone inventory in bulk, not for daily curator use

### 14.2 Page Header
- Title: "Slovak Phone Numbers Registry"
- Subtitle: "Admin-level phone inventory management"
- "+ Add Phone Number" button

### 14.3 Summary Cards (Optional)
4 small stat cards:
- In stock
- Assigned
- Lost
- Blocked

### 14.4 Filters
- Status dropdown (multiselect)
- Operator dropdown

### 14.5 Table
**Columns:**
1. Phone number
2. Status (badge)
3. Assigned to (student name or "Not assigned")
4. Operator
5. Type (Prepaid/Contract)
6. Activated on
7. Deactivated on
8. Notes (truncated)
9. Actions (edit, unassign, delete)

**Features:**
- Color-code status badges
- Click student name → go to student profile
- Sort by status, operator
- Search by phone number
- Bulk import capability (future enhancement)

### 14.6 Add/Edit Phone Modal
Form fields:
- Phone number
- Operator
- Type (Prepaid/Contract)
- Status (dropdown)
- Activated on (date picker)
- PIN / PUK
- Notes

---

## PHASE 15: Forms & Modals (Day 13-14)

### 15.1 Standardize Modal Components
Create reusable modal wrapper with:
- Header with title and close button
- Body with form
- Footer with Cancel and Submit buttons
- Loading state on submit
- Error handling

### 15.2 Form Components
Using React Hook Form + Zod:

**Forms to build:**
1. Add/Edit Student
2. Add/Edit Document
3. Add/Edit Visit (Police)
4. Add/Edit Visit (Medical)
5. Add/Edit Phone Number
6. Assign Phone to Student
7. Edit Residence

**Common patterns:**
- Field validation
- Error messages below inputs
- Disabled submit until valid
- Success feedback after submit

---

## PHASE 16: State Management & Data Flow (Day 14-15)

### 16.1 Zustand Stores
Create stores for:
- Students store
- Documents store
- Visits store
- Phone numbers store
- Curators store
- UI state (modals, filters)

**Example Students Store:**
```typescript
interface StudentsStore {
  students: Student[];
  loading: boolean;
  error: string | null;
  
  // Actions
  fetchStudents: () => Promise<void>;
  addStudent: (student: Omit<Student, 'id'>) => void;
  updateStudent: (id: string, data: Partial<Student>) => void;
  deleteStudent: (id: string) => void;
  getStudentById: (id: string) => Student | undefined;
}
```

### 16.2 Custom Hooks
Create hooks that use stores:
```typescript
// useStudents.ts
export const useStudents = () => {
  const students = useStudentsStore(state => state.students);
  const fetchStudents = useStudentsStore(state => state.fetchStudents);
  // ... return what components need
};
```

### 16.3 Mock Data Integration
- Initialize stores with mock data on app load
- Simulate async operations (add delay to simulate API calls)
- Prepare for future API integration

---

## PHASE 17: Polish & UX Refinements (Day 15-16)

### 17.1 Responsive Design
- Ensure layout works on different screen sizes
- Mobile: collapsible sidebar, stack cards
- Tablet: adjust grid layouts

### 17.2 Loading & Empty States
- Add skeleton loaders for all tables
- Empty state components for all lists
- Error states with retry buttons

### 17.3 Accessibility
- ARIA labels
- Keyboard navigation
- Focus management in modals
- Screen reader friendly

### 17.4 Micro-interactions
- Smooth transitions on hover
- Button loading spinners
- Toast notifications for success/error
- Confirmation dialogs for delete actions

### 17.5 Color-Coding & Visual Hierarchy
**Status colors:**
- Not started: gray
- In progress: blue
- Completed: green
- Overdue/Urgent: red
- Warning: yellow

**Apply consistently across:**
- Stage pills
- Document expiry indicators
- Visit status badges
- Phone status badges

---

## PHASE 18: Testing & Documentation (Day 16-17)

### 18.1 Manual Testing Checklist
- [ ] All navigation links work
- [ ] Filters update table/list correctly
- [ ] Forms validate input properly
- [ ] Add/Edit/Delete operations work
- [ ] Modal open/close works
- [ ] Tabs switch correctly
- [ ] Dates calculate correctly (days left)
- [ ] Search functionality works
- [ ] Sorting works on all tables
- [ ] Pagination works
- [ ] Responsive on mobile/tablet

### 18.2 Code Quality
- ESLint passes
- Prettier formatting
- Remove console.logs
- Remove unused imports
- Add comments for complex logic

### 18.3 Documentation
Create README with:
- Project overview
- Setup instructions
- Project structure explanation
- Available scripts
- Future enhancements (API integration, auth, etc.)

---

## Future Enhancements (Post-MVP)

### Backend Integration
- REST or GraphQL API
- Database (PostgreSQL or MongoDB)
- Authentication & authorization
- User roles (admin, curator, viewer)

### Advanced Features
- Real-time notifications (new visit, document expiring soon)
- Email reminders for expiring documents
- File upload for document scans
- Export data to Excel/PDF
- Analytics dashboard (students per month, success rates)
- Multi-language support (Ukrainian, Slovak, English)
- Dark mode

### Third-Party Integrations
- Calendar sync (Google Calendar, Outlook)
- SMS notifications for visits
- Payment gateway integration

---

## Development Timeline Estimate

| Phase | Description | Duration |
|-------|-------------|----------|
| 1 | Foundation & Setup | 1-2 days |
| 2 | Data Models & Types | 0.5-1 day |
| 3 | Design System & Base Components | 1.5-2 days |
| 4 | Routing & Navigation | 0.5 day |
| 5 | Dashboard Page | 1.5-2 days |
| 6 | Student List Page | 1-1.5 days |
| 7 | Student Detail - Core | 1 day |
| 8 | Student Detail - Overview Tab | 1 day |
| 9 | Student Detail - Documents Tab | 1 day |
| 10 | Student Detail - Residence & Visits | 1-1.5 days |
| 11 | Student Detail - Phone Tab (integrated) | 0.5-1 day |
| 12 | Expiring Documents Page | 1 day |
| 13 | Visits Page | 1-1.5 days |
| 14 | Phone Numbers Registry (Admin-only) | 0.5-1 day |
| 15 | Forms & Modals | 1-2 days |
| 16 | State Management & Data Flow | 1-1.5 days |
| 17 | Polish & UX Refinements | 1-2 days |
| 18 | Testing & Documentation | 1 day |

**Total Estimated Time: 16-23 days** (3-5 weeks for solo developer)

**Note:** Phone numbers are now managed in-context within student profiles, simplifying the curator workflow.

---

## Getting Started - First Steps

1. **Initialize project:**
   ```bash
   npm create vite@latest studim -- --template react-ts
   cd studim
   npm install
   ```

2. **Install all dependencies** (see Phase 1.2)

3. **Set up Tailwind CSS:**
   ```bash
   npm install -D tailwindcss postcss autoprefixer
   npx tailwindcss init -p
   ```

4. **Create folder structure** (see Project Structure section)

5. **Define TypeScript types** in `src/types/`

6. **Create mock data** in `src/data/mockData.ts`

7. **Build base UI components** in `src/components/ui/`

8. **Set up routing** with React Router

9. **Build layouts** (Sidebar, TopBar, MainLayout)

10. **Implement pages one by one** starting with Dashboard

---

## Key Design Principles to Follow

1. **Consistency:** Use the same components, colors, spacing throughout
2. **Clarity:** Information hierarchy should be obvious
3. **Simplicity:** Don't overcomplicate - users are coming from Excel
4. **Feedback:** Always show loading, success, error states
5. **Accessibility:** Keyboard navigation, ARIA labels, good color contrast
6. **Performance:** Lazy load routes, memoize expensive computations
7. **Scalability:** Write code that's easy to extend with real API later

---

## Color Palette Recommendation

```javascript
// tailwind.config.js
module.exports = {
  theme: {
    extend: {
      colors: {
        primary: {
          50: '#eff6ff',
          100: '#dbeafe',
          200: '#bfdbfe',
          300: '#93c5fd',
          400: '#60a5fa',
          500: '#3b82f6', // Main primary
          600: '#2563eb',
          700: '#1d4ed8',
          800: '#1e40af',
          900: '#1e3a8a',
        },
        success: {
          DEFAULT: '#10b981',
          light: '#d1fae5',
        },
        warning: {
          DEFAULT: '#f59e0b',
          light: '#fef3c7',
        },
        error: {
          DEFAULT: '#ef4444',
          light: '#fee2e2',
        },
        // Stage colors
        stage: {
          application: '#6366f1', // indigo
          contract: '#8b5cf6', // purple
          admission: '#3b82f6', // blue
          nostrification: '#06b6d4', // cyan
          residence: '#10b981', // green
          studying: '#84cc16', // lime
        }
      }
    }
  }
}
```

---

## Component Reusability Examples

**Status Badge:**
```typescript
<StatusBadge 
  status="in_progress" 
  variant="stage" // or "document" or "visit"
/>
// Automatically maps to correct color and text
```

**Data Table:**
```typescript
<DataTable
  columns={columns}
  data={data}
  sortable
  pagination
  onRowClick={(row) => navigate(`/students/${row.id}`)}
  emptyState={<EmptyState title="No students found" />}
/>
```

**Stat Card:**
```typescript
<StatCard
  icon={UsersIcon}
  label="Total Students"
  value={247}
  trend={{ value: 12, direction: 'up', period: 'this month' }}
  color="primary"
/>
```

---

## Success Criteria

✅ **User can:**
- See overview of all students and their stages
- Filter and search students easily
- View detailed student profile with all info in one place
- Track documents and see which are expiring soon
- Manage police and medical visits
- Assign and manage Slovak phone numbers directly in student profiles (curator workflow)
- Access phone numbers inventory in admin settings (admin-only)
- Add, edit, delete students, documents, visits, phone numbers

✅ **UI is:**
- Clean, modern, professional
- Intuitive for non-technical users
- Responsive on different screen sizes
- Fast and performant

✅ **Code is:**
- Well-organized and maintainable
- Type-safe with TypeScript
- Ready for backend integration
- Reusable components

---

## Next Steps After Plan

1. Review this plan with stakeholders
2. Clarify any requirements
3. Start Phase 1: Project setup
4. Build incrementally, test frequently
5. Get user feedback early (after Dashboard + Student List are done)
6. Iterate based on feedback

---

**Let's build this! 🚀**
