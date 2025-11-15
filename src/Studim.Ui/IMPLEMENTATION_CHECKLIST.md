# Implementation Checklist - Phone Number Management Update

## Overview
This checklist ensures all aspects of the phone number management redesign are properly implemented.

---

## Phase 1: Remove Old Phone Numbers Page ❌

### Navigation Updates
- [ ] Remove "Phone Numbers" item from `Sidebar.tsx` navigation array
- [ ] Update sidebar active state logic (remove phone numbers route)
- [ ] Remove phone numbers icon import (if not reused elsewhere)
- [ ] Test: Verify sidebar only shows 4 main items

### Routing Updates
- [ ] Remove `/phone-numbers` route from `App.tsx`
- [ ] Remove `PhoneNumbers.tsx` import (or move to Settings folder)
- [ ] Test: Navigate to `/phone-numbers` should show 404 or redirect

### Dashboard Updates
- [ ] Remove "Slovak Phone Numbers Widget" from `Dashboard.tsx`
- [ ] Remove associated phone stats calculation
- [ ] Update dashboard grid layout (one less widget)
- [ ] Test: Dashboard loads without phone widget

---

## Phase 2: Add Phone Indicator to Student List ✅

### Student List Table Updates
- [ ] Add new column definition for phone indicator
- [ ] Create `PhoneIndicator` component:
  ```typescript
  // Returns: phone icon if has number, gray icon if not
  <PhoneIndicator hasPhone={student.phoneNumberId !== null} />
  ```
- [ ] Add phone indicator to table row mapping
- [ ] Style phone indicator (icon size, colors)
- [ ] Add tooltip: "Has phone number" / "No phone number"
- [ ] Update table column widths/responsive behavior
- [ ] Test: Icons display correctly for all students

### Mock Data Updates
- [ ] Ensure some students have `phoneNumberId` assigned
- [ ] Ensure some students have `phoneNumberId: null`
- [ ] Test: Mix of students with and without phones visible

---

## Phase 3: Add Phone Number Tab to Student Detail ✅

### Student Detail Layout
- [ ] Add "Slovak Phone Number" to tabs array
- [ ] Create tab icon (phone icon)
- [ ] Add tab routing/state management
- [ ] Update tab component to include new tab
- [ ] Test: Tab appears and is clickable

### Create PhoneNumberSection Component
- [ ] Create `src/components/students/PhoneNumberSection.tsx`
- [ ] Implement conditional rendering:
  - If no phone: EmptyState
  - If has phone: PhoneCard
- [ ] Add proper TypeScript types
- [ ] Test: Component renders in both states

---

## Phase 4: Implement Empty State (No Phone Assigned) ✅

### EmptyState Component
- [ ] Create empty state layout:
  - [ ] Phone icon (large, centered)
  - [ ] Title: "No Slovak phone number assigned yet"
  - [ ] Description text about SIM card assignment
  - [ ] Primary button: "Assign phone number"
- [ ] Style with existing design system
- [ ] Add proper spacing and alignment
- [ ] Make responsive for mobile
- [ ] Test: Looks good on all screen sizes

### Button Interaction
- [ ] Connect "Assign phone number" button to modal state
- [ ] Test: Clicking button opens modal

---

## Phase 5: Implement Assigned Phone Card ✅

### PhoneCard Component
- [ ] Create `src/components/students/PhoneCard.tsx`
- [ ] Display fields:
  - [ ] Phone number (large, formatted)
  - [ ] Status badge (color-coded)
  - [ ] Operator name
  - [ ] Type (Prepaid/Contract)
  - [ ] Activated on date
  - [ ] Deactivated on date (if applicable)
  - [ ] PIN (masked, click to reveal)
  - [ ] PUK (masked, click to reveal)
  - [ ] Notes textarea/field
- [ ] Style as card with proper spacing
- [ ] Add action buttons:
  - [ ] "Change number" button
  - [ ] "Mark as lost" button or status dropdown
- [ ] Test: All fields display correctly

### Phone Number Formatting
- [ ] Create utility function: `formatPhoneNumber()`
- [ ] Format: +421 XXX XXX XXX
- [ ] Test: Various phone formats display correctly

### PIN/PUK Reveal
- [ ] Implement click-to-reveal for PIN
- [ ] Implement click-to-reveal for PUK
- [ ] Add eye icon toggle
- [ ] Security: Don't log unmasked values
- [ ] Test: Toggle works, values masked by default

---

## Phase 6: Create Phone Assignment Modal ✅

### AssignPhoneModal Component
- [ ] Create `src/components/students/AssignPhoneModal.tsx`
- [ ] Extend base Modal component
- [ ] Add modal title: "Assign Slovak phone number"
- [ ] Add close button (X)
- [ ] Implement outside-click to close
- [ ] Implement Escape key to close
- [ ] Test: Modal opens and closes correctly

### Available Numbers Table
- [ ] Fetch available phones (status: "In stock")
- [ ] Create table with columns:
  - [ ] Selection radio/checkbox
  - [ ] Phone number
  - [ ] Operator
  - [ ] Type
  - [ ] Notes (truncated)
- [ ] Style table (same as other tables)
- [ ] Add hover states on rows
- [ ] Make rows clickable to select
- [ ] Test: Table displays available numbers

### Selection Logic
- [ ] Implement single-select radio buttons
- [ ] Highlight selected row
- [ ] Store selected phone ID in state
- [ ] Enable/disable "Assign" button based on selection
- [ ] Test: Can select and deselect numbers

### Assignment Actions
- [ ] "Cancel" button → close modal, reset selection
- [ ] "Assign" button → call assignment function
- [ ] Show loading state during assignment
- [ ] Show success message/toast after assignment
- [ ] Close modal after successful assignment
- [ ] Update student data with new phone number
- [ ] Test: Assignment flow works end-to-end

### Empty State in Modal
- [ ] If no phones available, show empty state
- [ ] Message: "No phone numbers available. Please add numbers in admin settings."
- [ ] Link to admin settings (if user has access)
- [ ] Test: Empty state displays when no phones available

---

## Phase 7: Implement Change Number Flow ✅

### Change Number Button
- [ ] Add "Change number" button to PhoneCard
- [ ] Open same AssignPhoneModal
- [ ] Pass current phone ID to modal
- [ ] Test: Button opens modal correctly

### Modal Modifications for Change
- [ ] Highlight current phone number in table
- [ ] Add badge: "Current" next to current phone
- [ ] Show different title: "Change Slovak phone number"
- [ ] Button text: "Change" instead of "Assign"
- [ ] Test: Current phone is visually distinct

### Change Logic
- [ ] Unassign current phone (set to "In stock")
- [ ] Assign new selected phone
- [ ] Update student record
- [ ] Show confirmation: "Phone number changed successfully"
- [ ] Test: Change flow works correctly

---

## Phase 8: Implement Mark as Lost Feature ✅

### Mark as Lost Button
- [ ] Add "Mark as lost" button to PhoneCard
- [ ] Style as danger/warning button
- [ ] Test: Button appears on assigned phone card

### Confirmation Dialog
- [ ] Show confirmation modal before marking
- [ ] Message: "Are you sure you want to mark this phone as lost?"
- [ ] Warning: Explain phone will be marked unusable
- [ ] Actions: "Cancel" and "Mark as Lost"
- [ ] Test: Confirmation appears

### Mark as Lost Logic
- [ ] Update phone status to "Lost"
- [ ] Unassign from student (set studentId to null)
- [ ] Update student record (remove phoneNumberId)
- [ ] Show success message
- [ ] Return to empty state in student profile
- [ ] Test: Phone marked as lost, student updated

---

## Phase 9: Create Settings Page with Phone Registry ✅

### Settings Page Structure
- [ ] Create `src/pages/Settings.tsx`
- [ ] Add route: `/settings` in `App.tsx`
- [ ] Create settings navigation sidebar/tabs
- [ ] Add "Phone Numbers Registry" section
- [ ] Test: Settings page accessible

### Phone Numbers Registry View
- [ ] Create `src/components/settings/PhoneNumbersRegistry.tsx`
- [ ] Add page header: "Slovak Phone Numbers Registry"
- [ ] Add subtitle: "Admin-level phone inventory management"
- [ ] Add "+ Add Phone Number" button
- [ ] Test: Registry view renders

### Summary Stats Cards
- [ ] Create 4 stat cards:
  - [ ] In Stock count (blue)
  - [ ] Assigned count (green)
  - [ ] Lost count (red)
  - [ ] Blocked count (orange)
- [ ] Calculate counts from phone data
- [ ] Style consistently with dashboard stats
- [ ] Test: Counts are accurate

### Phone Numbers Table (Admin)
- [ ] Create full table with columns:
  - [ ] Phone number
  - [ ] Status badge
  - [ ] Assigned to (student name or "-")
  - [ ] Operator
  - [ ] Type
  - [ ] Activated on
  - [ ] Deactivated on
  - [ ] Notes (truncated)
  - [ ] Actions (edit, delete)
- [ ] Make student name clickable → navigate to student
- [ ] Add sorting capability
- [ ] Add pagination
- [ ] Test: Table displays all phones

### Filters
- [ ] Status multiselect dropdown
- [ ] Operator dropdown
- [ ] Search by phone number
- [ ] Clear filters button
- [ ] Test: Filters work correctly

### Add Phone Number Modal
- [ ] Create form modal for adding new phone
- [ ] Fields:
  - [ ] Phone number (required, validated)
  - [ ] Operator (dropdown)
  - [ ] Type (Prepaid/Contract radio)
  - [ ] PIN (optional)
  - [ ] PUK (optional)
  - [ ] Notes (textarea)
- [ ] Validation: phone number format, uniqueness
- [ ] Submit: Add to phone numbers store
- [ ] Test: Can add new phone successfully

### Edit Phone Number
- [ ] Create edit modal (reuse add modal)
- [ ] Pre-fill with existing phone data
- [ ] Allow status change
- [ ] Prevent phone number change if assigned
- [ ] Test: Can edit phone details

### Delete Phone Number
- [ ] Add delete button with confirmation
- [ ] Prevent deletion if assigned to student
- [ ] Show warning: "This phone is assigned to [Student]. Unassign first."
- [ ] Delete from store if allowed
- [ ] Test: Deletion logic works correctly

---

## Phase 10: State Management Updates ✅

### Phone Numbers Store
- [ ] Ensure existing `phoneNumbersStore.ts` has all methods:
  - [ ] `getAvailablePhones()` - filter by status: "In stock"
  - [ ] `assignPhoneToStudent(phoneId, studentId)`
  - [ ] `unassignPhone(phoneId)`
  - [ ] `markPhoneAsLost(phoneId)`
  - [ ] `changePhoneStatus(phoneId, newStatus)`
  - [ ] `addPhoneNumber(phoneData)`
  - [ ] `updatePhoneNumber(phoneId, updates)`
  - [ ] `deletePhoneNumber(phoneId)`
- [ ] Test: All store methods work correctly

### Students Store Updates
- [ ] Ensure `updateStudent()` can update `phoneNumberId`
- [ ] Add helper: `assignPhoneNumber(studentId, phoneId)`
- [ ] Add helper: `removePhoneNumber(studentId)`
- [ ] Test: Student phone assignment updates correctly

### State Synchronization
- [ ] When assigning phone:
  - [ ] Update student.phoneNumberId
  - [ ] Update phone.studentId
  - [ ] Update phone.status to "Assigned"
- [ ] When unassigning phone:
  - [ ] Set student.phoneNumberId to null
  - [ ] Set phone.studentId to null
  - [ ] Update phone.status to "In stock"
- [ ] Test: State stays synchronized

---

## Phase 11: Mock Data Updates ✅

### Phone Numbers Mock Data
- [ ] Create 20-30 mock phone numbers
- [ ] Statuses distribution:
  - [ ] 10-12 "In stock"
  - [ ] 10-15 "Assigned"
  - [ ] 2-3 "Lost"
  - [ ] 1-2 "Blocked"
  - [ ] 1-2 "Inactive"
- [ ] Various operators (Orange, Telekom, O2, etc.)
- [ ] Mix of Prepaid and Contract types
- [ ] Test: Realistic data displays

### Students Mock Data
- [ ] Assign phones to 10-15 students
- [ ] Leave 35-40 students without phones
- [ ] Ensure phoneNumberId references valid phone IDs
- [ ] Test: Student-phone relationships correct

---

## Phase 12: Accessibility ✅

### Keyboard Navigation
- [ ] Tab through student list table
- [ ] Tab through phone assignment modal
- [ ] Tab through settings registry table
- [ ] Enter/Space to select phones in modal
- [ ] Escape to close modals
- [ ] Test: All interactions keyboard-accessible

### ARIA Labels
- [ ] Add aria-label to phone indicator icons
- [ ] Add aria-label to status badges
- [ ] Add aria-describedby for form fields
- [ ] Add role="dialog" to modals
- [ ] Add aria-live for success messages
- [ ] Test: Screen reader announces correctly

### Focus Management
- [ ] Focus modal close button when opening
- [ ] Return focus to trigger button when closing
- [ ] Trap focus within modal
- [ ] Visible focus indicators (outline)
- [ ] Test: Focus behavior is intuitive

### Color Contrast
- [ ] Check phone indicator icon contrast
- [ ] Check status badge contrast
- [ ] Check button contrast
- [ ] All meet WCAG AA standard (4.5:1)
- [ ] Test: Use contrast checker tool

---

## Phase 13: Responsive Design ✅

### Mobile - Student List
- [ ] Phone indicator column visible
- [ ] Stack columns on small screens
- [ ] Test: Readable on 320px width

### Mobile - Student Detail
- [ ] Tabs scroll horizontally if needed
- [ ] Phone card stacks vertically
- [ ] Buttons stack on small screens
- [ ] Modal is full-screen on mobile
- [ ] Test: Usable on mobile devices

### Tablet - Phone Registry
- [ ] Table columns adjust width
- [ ] Stats cards in 2x2 grid
- [ ] Modal width adapts
- [ ] Test: Good layout on tablet

---

## Phase 14: Error Handling ✅

### Assignment Errors
- [ ] Handle: Phone already assigned
- [ ] Handle: Student already has phone
- [ ] Handle: Network error during assignment
- [ ] Show user-friendly error messages
- [ ] Test: Errors display correctly

### Validation Errors
- [ ] Phone number format validation
- [ ] Duplicate phone number check
- [ ] Required fields validation
- [ ] Show inline error messages
- [ ] Test: Validation prevents bad data

### Edge Cases
- [ ] Handle: No phones available
- [ ] Handle: Deleting last phone
- [ ] Handle: Concurrent updates
- [ ] Test: Edge cases handled gracefully

---

## Phase 15: Success Feedback ✅

### Toast Notifications
- [ ] Success: "Phone number assigned successfully"
- [ ] Success: "Phone number changed"
- [ ] Success: "Phone marked as lost"
- [ ] Success: "Phone number added"
- [ ] Success: "Phone number updated"
- [ ] Error: "Failed to assign phone number"
- [ ] Test: Toasts appear and dismiss

### Visual Feedback
- [ ] Loading spinner during assignment
- [ ] Disabled state for buttons during operation
- [ ] Checkmark animation on success
- [ ] Test: Loading states work correctly

---

## Phase 16: Performance ✅

### Optimization
- [ ] Memoize phone list filtering
- [ ] Lazy load phone assignment modal
- [ ] Optimize table rendering (virtualization if >100 items)
- [ ] Debounce search inputs
- [ ] Test: No lag when filtering/searching

### Data Loading
- [ ] Load phone data on app init
- [ ] Cache available phones list
- [ ] Invalidate cache after changes
- [ ] Test: Data loads quickly

---

## Phase 17: Testing ✅

### Unit Tests (if applicable)
- [ ] Test phone assignment logic
- [ ] Test phone number formatting
- [ ] Test status change logic
- [ ] Test filters and search
- [ ] Test: All tests pass

### Integration Tests
- [ ] Test full assignment flow
- [ ] Test change number flow
- [ ] Test mark as lost flow
- [ ] Test admin phone management
- [ ] Test: Flows work end-to-end

### Manual Testing Checklist
- [ ] Assign phone to student without phone
- [ ] Change phone for student with phone
- [ ] Mark phone as lost
- [ ] Unassign phone manually (admin)
- [ ] Add new phone (admin)
- [ ] Edit phone details (admin)
- [ ] Delete phone (admin)
- [ ] Filter phones by status
- [ ] Search phones
- [ ] Navigate from phone registry to student
- [ ] Test on Chrome, Firefox, Safari
- [ ] Test on mobile device
- [ ] Test keyboard navigation
- [ ] Test screen reader

---

## Phase 18: Documentation ✅

### Code Comments
- [ ] Add JSDoc comments to components
- [ ] Document prop types
- [ ] Explain complex logic
- [ ] Test: Code is well-documented

### README Updates
- [ ] Update feature list
- [ ] Add phone management workflow
- [ ] Update screenshots/diagrams
- [ ] Test: README is accurate

---

## Final Checklist Before Deployment ✅

### Code Quality
- [ ] ESLint passes (no errors)
- [ ] Prettier formatting applied
- [ ] No console.logs or debugger statements
- [ ] No unused imports
- [ ] TypeScript compiles without errors
- [ ] Test: Code quality checks pass

### Visual QA
- [ ] No layout shifts
- [ ] Consistent spacing
- [ ] Proper alignment
- [ ] Icons aligned correctly
- [ ] Colors match design system
- [ ] Test: Visual polish complete

### User Flows
- [ ] Can complete all curator workflows
- [ ] Can complete all admin workflows
- [ ] No broken links or navigation
- [ ] All modals open and close
- [ ] All forms submit successfully
- [ ] Test: All flows work

### Performance
- [ ] Page load time < 2 seconds
- [ ] No console errors
- [ ] No memory leaks
- [ ] Smooth animations
- [ ] Test: App performs well

### Browser Compatibility
- [ ] Works in Chrome
- [ ] Works in Firefox
- [ ] Works in Safari
- [ ] Works in Edge
- [ ] Test: Cross-browser compatible

### Mobile Testing
- [ ] Works on iPhone
- [ ] Works on Android
- [ ] Touch targets are 44px+
- [ ] No horizontal scroll
- [ ] Test: Mobile experience good

---

## Success Metrics

After implementation, verify:
- ✅ Phone assignment takes < 1 minute (vs 3+ minutes before)
- ✅ 0 page navigations for phone assignment (vs 4 before)
- ✅ Curators can complete workflow without training
- ✅ Phone indicator visible in student list
- ✅ No "Phone Numbers" in main navigation
- ✅ Admin registry accessible but not in daily workflow

---

## Rollback Plan

If issues arise:
1. Keep old phone numbers page code in separate branch
2. Can quickly re-add route if needed
3. Database unchanged, can revert UI only
4. Monitor error logs and user feedback
5. Have hotfix ready for critical issues

---

**Total Estimated Implementation Time:** 2-3 days for experienced developer

**Priority:** High - significantly improves curator UX

**Dependencies:** None - can implement independently

**Status:** Ready for implementation ✅
