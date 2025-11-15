# StudentDetail Page - Refactoring Plan

## Issues with Current Implementation

### 1. **Monolithic Component Structure**
- **Problem:** All logic and UI in a single 470+ line file
- **Impact:** Hard to maintain, test, and reuse
- **Solution:** Break into smaller, focused components

### 2. **Missing Visual Components**
- **Problem:** No stage stepper/timeline visualization
- **Impact:** Users can't see progress at a glance
- **Solution:** Create interactive stage progress component

### 3. **Inconsistent Tab Content Structure**
- **Problem:** Each tab has different patterns and layouts
- **Impact:** Inconsistent user experience
- **Solution:** Standardize tab content patterns

### 4. **Limited Interactivity**
- **Problem:** No edit functionality, no modal interactions, no state updates
- **Impact:** Static, view-only experience
- **Solution:** Add modals, forms, and actions

### 5. **Poor Data Display in Overview**
- **Problem:** Overview tab shows generic stats instead of meaningful insights
- **Impact:** Users need to click through tabs to find important info
- **Solution:** Create alert cards for urgent items (expiring docs, upcoming visits)

### 6. **Missing Phone Assignment Flow**
- **Problem:** Phone tab only shows data, no assignment modal
- **Impact:** Can't actually assign phones
- **Solution:** Build phone assignment modal with selection UI

### 7. **No Loading/Error States**
- **Problem:** No handling for async operations
- **Impact:** Poor UX during data fetching
- **Solution:** Add loading skeletons and error boundaries

---

## Refactoring Strategy

### Phase 1: Component Extraction (Priority: HIGH)

Create dedicated feature components in `src/components/students/`:

#### 1.1 StudentHeader Component
**File:** `src/components/students/StudentHeader.tsx`
**Purpose:** Reusable student profile header
**Props:**
```typescript
interface StudentHeaderProps {
  student: Student;
  curator?: Curator;
  onEdit: () => void;
}
```
**Features:**
- Avatar placeholder with initials
- Name, email, phone display
- Parent contact info (collapsible)
- Current stage badge
- Quick action buttons (Edit, Add Document, etc.)
- City/University/Program info grid

#### 1.2 StageProgressStepper Component
**File:** `src/components/students/StageProgressStepper.tsx`
**Purpose:** Visual timeline of student journey
**Props:**
```typescript
interface StageProgressStepperProps {
  currentStage: StudentStage;
  stages?: StageProgress[];
  onStageClick?: (stage: StudentStage) => void;
}
```
**Features:**
- Horizontal stepper with 6 stages
- Color-coded status (completed: green, current: blue, pending: gray)
- Checkmarks for completed stages
- Current stage highlighted
- Tooltips with dates (when started/completed)
- Optional clickable stages to see details

#### 1.3 DocumentsTabContent Component
**File:** `src/components/students/tabs/DocumentsTabContent.tsx`
**Purpose:** Dedicated documents tab
**Props:**
```typescript
interface DocumentsTabContentProps {
  studentId: string;
  documents: Document[];
  onAddDocument: () => void;
  onEditDocument: (doc: Document) => void;
}
```
**Features:**
- Add document button
- Sortable document table
- Expiry date color coding
- Document type icons
- Edit/delete actions
- Empty state when no documents

#### 1.4 VisitsTabContent Component
**File:** `src/components/students/tabs/VisitsTabContent.tsx`
**Purpose:** Residence and visits management
**Props:**
```typescript
interface VisitsTabContentProps {
  student: Student;
  visits: Visit[];
  onBookVisit: () => void;
  onEditVisit: (visit: Visit) => void;
}
```
**Features:**
- Residence information card (if exists)
- Book visit button
- Visits table with filters (Police/Medical)
- Visit status badges
- Edit/cancel actions

#### 1.5 PhoneTabContent Component
**File:** `src/components/students/tabs/PhoneTabContent.tsx`
**Purpose:** Phone number assignment and management
**Props:**
```typescript
interface PhoneTabContentProps {
  studentId: string;
  phoneNumber?: PhoneNumber;
  onAssignPhone: () => void;
  onUnassignPhone: () => void;
  onMarkLost: () => void;
}
```
**Features:**
- Assigned phone display card (if exists)
- Phone details (number, operator, PIN/PUK, status)
- Action buttons (Unassign, Mark as Lost)
- Phone assignment button (if not assigned)
- Shows available phones from pool

#### 1.6 OverviewTabContent Component
**File:** `src/components/students/tabs/OverviewTabContent.tsx`
**Purpose:** Student overview with key insights
**Props:**
```typescript
interface OverviewTabContentProps {
  student: Student;
  documents: Document[];
  visits: Visit[];
  phoneNumber?: PhoneNumber;
}
```
**Features:**
- Stage progress stepper (using StageProgressStepper)
- Alert cards for urgent items:
  - Expiring documents (red if < 7 days, yellow if < 30 days)
  - Upcoming visits
  - Missing phone number
- Quick stats grid (document count, visit count, etc.)
- Residence card (if applicable)

---

### Phase 2: Modal Components (Priority: HIGH)

Create modal components in `src/components/students/modals/`:

#### 2.1 AssignPhoneModal Component
**File:** `src/components/students/modals/AssignPhoneModal.tsx`
**Purpose:** Modal to assign phone from available pool
**Props:**
```typescript
interface AssignPhoneModalProps {
  isOpen: boolean;
  onClose: () => void;
  studentId: string;
  studentName: string;
  availablePhones: PhoneNumber[];
  onAssign: (phoneId: string) => void;
}
```
**Features:**
- Search/filter available phones
- Phone cards showing: number, operator, type
- Radio selection for phone
- Confirm assignment button
- Close/cancel button
- Empty state if no phones available

#### 2.2 EditStudentModal Component
**File:** `src/components/students/modals/EditStudentModal.tsx`
**Purpose:** Edit student information
**Props:**
```typescript
interface EditStudentModalProps {
  isOpen: boolean;
  onClose: () => void;
  student: Student;
  onSave: (updates: Partial<Student>) => void;
}
```
**Features:**
- Form with all student fields
- Validation (React Hook Form + Zod)
- Save/Cancel buttons
- Loading state during save

#### 2.3 AddDocumentModal Component
**File:** `src/components/students/modals/AddDocumentModal.tsx`
**Purpose:** Add new document for student
**Props:**
```typescript
interface AddDocumentModalProps {
  isOpen: boolean;
  onClose: () => void;
  studentId: string;
  onAdd: (document: Omit<Document, 'id'>) => void;
}
```
**Features:**
- Document type select
- Status select
- Issue/expiry date pickers
- Notes textarea
- Save/Cancel buttons

#### 2.4 BookVisitModal Component
**File:** `src/components/students/modals/BookVisitModal.tsx`
**Purpose:** Book police or medical visit
**Props:**
```typescript
interface BookVisitModalProps {
  isOpen: boolean;
  onClose: () => void;
  studentId: string;
  onBook: (visit: Omit<Visit, 'id'>) => void;
}
```
**Features:**
- Visit type select (Police/Medical)
- Date/time picker
- City select
- Place input
- PIN code input (for medical)
- Notes textarea
- Book/Cancel buttons

---

### Phase 3: Feature Components (Priority: MEDIUM)

#### 3.1 AlertCard Component
**File:** `src/components/students/AlertCard.tsx`
**Purpose:** Reusable alert card for overview
**Props:**
```typescript
interface AlertCardProps {
  title: string;
  severity: 'error' | 'warning' | 'info';
  icon?: React.ReactNode;
  children: React.ReactNode;
  action?: { label: string; onClick: () => void };
}
```
**Features:**
- Color-coded border (red/yellow/blue)
- Icon on left
- Title with severity styling
- Content area
- Optional action button

#### 3.2 QuickStatCard Component
**File:** `src/components/students/QuickStatCard.tsx`
**Purpose:** Small stat display card
**Props:**
```typescript
interface QuickStatCardProps {
  label: string;
  value: string | number;
  icon?: React.ReactNode;
  variant?: 'default' | 'success' | 'warning' | 'error';
}
```

#### 3.3 ResidenceCard Component
**File:** `src/components/students/ResidenceCard.tsx`
**Purpose:** Display residence information
**Props:**
```typescript
interface ResidenceCardProps {
  residence: Residence;
  onEdit?: () => void;
}
```

---

### Phase 4: Refactored StudentDetail Structure (Priority: HIGH)

**File:** `src/pages/StudentDetail.tsx` (REFACTORED)

**New Structure:**
```typescript
export default function StudentDetail() {
  // 1. Hooks & State
  const { id } = useParams();
  const navigate = useNavigate();
  const [activeTab, setActiveTab] = useState('overview');
  const [isEditModalOpen, setIsEditModalOpen] = useState(false);
  const [isPhoneModalOpen, setIsPhoneModalOpen] = useState(false);
  const [isDocModalOpen, setIsDocModalOpen] = useState(false);
  const [isVisitModalOpen, setIsVisitModalOpen] = useState(false);
  
  // 2. Data Fetching
  const student = useStudentsStore(state => state.getStudentById(id));
  const documents = useDocumentsStore(state => state.getDocumentsByStudentId(id));
  const visits = useVisitsStore(state => state.getVisitsByStudentId(id));
  const phoneNumber = usePhoneNumbersStore(state => state.getPhoneByStudentId(id));
  const availablePhones = usePhoneNumbersStore(state => state.getAvailablePhones());
  const curator = useMemo(() => mockCurators.find(c => c.id === student?.curatorId), [student]);
  
  // 3. Event Handlers
  const handleEditStudent = () => setIsEditModalOpen(true);
  const handleAssignPhone = () => setIsPhoneModalOpen(true);
  const handleAddDocument = () => setIsDocModalOpen(true);
  const handleBookVisit = () => setIsVisitModalOpen(true);
  
  const handleSaveStudent = (updates: Partial<Student>) => {
    // Update student in store
    setIsEditModalOpen(false);
  };
  
  const handlePhoneAssignment = (phoneId: string) => {
    // Assign phone logic
    setIsPhoneModalOpen(false);
  };
  
  // 4. Render
  if (!student) return <StudentNotFound />;
  
  return (
    <div className="space-y-6">
      {/* Back Button */}
      <Button variant="outline" onClick={() => navigate('/students')}>
        ← Back
      </Button>
      
      {/* Student Header - EXTRACTED COMPONENT */}
      <StudentHeader
        student={student}
        curator={curator}
        onEdit={handleEditStudent}
      />
      
      {/* Tabs - CLEANER STRUCTURE */}
      <Tabs
        tabs={STUDENT_TABS}
        activeTab={activeTab}
        onChange={setActiveTab}
      >
        {activeTab === 'overview' && (
          <OverviewTabContent
            student={student}
            documents={documents}
            visits={visits}
            phoneNumber={phoneNumber}
          />
        )}
        
        {activeTab === 'documents' && (
          <DocumentsTabContent
            studentId={student.id}
            documents={documents}
            onAddDocument={handleAddDocument}
          />
        )}
        
        {activeTab === 'visits' && (
          <VisitsTabContent
            student={student}
            visits={visits}
            onBookVisit={handleBookVisit}
          />
        )}
        
        {activeTab === 'phone' && (
          <PhoneTabContent
            studentId={student.id}
            phoneNumber={phoneNumber}
            onAssignPhone={handleAssignPhone}
          />
        )}
      </Tabs>
      
      {/* Modals - CLEAN SEPARATION */}
      <EditStudentModal
        isOpen={isEditModalOpen}
        onClose={() => setIsEditModalOpen(false)}
        student={student}
        onSave={handleSaveStudent}
      />
      
      <AssignPhoneModal
        isOpen={isPhoneModalOpen}
        onClose={() => setIsPhoneModalOpen(false)}
        studentId={student.id}
        studentName={`${student.firstName} ${student.lastName}`}
        availablePhones={availablePhones}
        onAssign={handlePhoneAssignment}
      />
      
      <AddDocumentModal
        isOpen={isDocModalOpen}
        onClose={() => setIsDocModalOpen(false)}
        studentId={student.id}
        onAdd={(doc) => {
          // Add document logic
          setIsDocModalOpen(false);
        }}
      />
      
      <BookVisitModal
        isOpen={isVisitModalOpen}
        onClose={() => setIsVisitModalOpen(false)}
        studentId={student.id}
        onBook={(visit) => {
          // Book visit logic
          setIsVisitModalOpen(false);
        }}
      />
    </div>
  );
}
```

**Benefits:**
- Main component only ~100 lines
- Clear separation of concerns
- Easy to test each component
- Reusable components
- Better performance (component-level memoization)
- Easier to add new features

---

## Implementation Order

### Week 1: Foundation Components
1. **Day 1-2:** Create base components
   - StudentHeader
   - StageProgressStepper
   - AlertCard
   - QuickStatCard
   - ResidenceCard

2. **Day 3-4:** Create tab content components
   - OverviewTabContent
   - DocumentsTabContent
   - VisitsTabContent
   - PhoneTabContent

3. **Day 5:** Create modal components
   - AssignPhoneModal
   - AddDocumentModal
   - BookVisitModal
   - EditStudentModal

### Week 2: Integration & Polish
1. **Day 1-2:** Refactor StudentDetail.tsx
   - Extract logic
   - Integrate new components
   - Add state management

2. **Day 3:** Add interactions
   - Phone assignment flow
   - Document add/edit
   - Visit booking

3. **Day 4-5:** Polish & Testing
   - Loading states
   - Error handling
   - Responsive design
   - Accessibility

---

## File Structure After Refactoring

```
src/
├── components/
│   ├── students/
│   │   ├── StudentHeader.tsx           # NEW
│   │   ├── StageProgressStepper.tsx    # NEW
│   │   ├── AlertCard.tsx               # NEW
│   │   ├── QuickStatCard.tsx           # NEW
│   │   ├── ResidenceCard.tsx           # NEW
│   │   ├── tabs/
│   │   │   ├── OverviewTabContent.tsx  # NEW
│   │   │   ├── DocumentsTabContent.tsx # NEW
│   │   │   ├── VisitsTabContent.tsx    # NEW
│   │   │   └── PhoneTabContent.tsx     # NEW
│   │   └── modals/
│   │       ├── AssignPhoneModal.tsx    # NEW
│   │       ├── AddDocumentModal.tsx    # NEW
│   │       ├── BookVisitModal.tsx      # NEW
│   │       └── EditStudentModal.tsx    # NEW
│   └── ui/
│       └── ... (existing)
└── pages/
    └── StudentDetail.tsx               # REFACTORED (from 470 to ~100 lines)
```

---

## Testing Strategy

1. **Component Testing:**
   - Unit tests for each component
   - Storybook for visual testing

2. **Integration Testing:**
   - Test modal flows
   - Test tab navigation
   - Test data updates

3. **E2E Testing:**
   - Complete user journey: view student → assign phone → add document

---

## Success Metrics

- **Code Quality:** Reduced file size from 470 to ~100 lines
- **Maintainability:** 13 focused, reusable components
- **User Experience:** Interactive modals, clear visual feedback
- **Performance:** Component-level memoization, lazy loading
- **Accessibility:** ARIA labels, keyboard navigation
