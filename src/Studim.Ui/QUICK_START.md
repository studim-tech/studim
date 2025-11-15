# Quick Start Guide

## Immediate Next Steps (Copy-Paste Ready)

### Step 1: Initialize Project (5 min)

```bash
# Create React + TypeScript project with Vite
npm create vite@latest . -- --template react-ts

# Install dependencies
npm install
```

### Step 2: Install All Dependencies (5 min)

```bash
# Core dependencies
npm install react-router-dom zustand @tanstack/react-query

# UI & Styling
npm install -D tailwindcss postcss autoprefixer
npm install @headlessui/react lucide-react clsx tailwind-merge

# Forms & Validation
npm install react-hook-form zod @hookform/resolvers

# Charts
npm install recharts

# Date utilities
npm install date-fns

# Development tools
npm install -D @types/node prettier eslint-config-prettier
```

### Step 3: Configure Tailwind CSS (10 min)

```bash
npx tailwindcss init -p
```

**Update `tailwind.config.js`:**
```javascript
/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        primary: {
          50: '#eff6ff',
          100: '#dbeafe',
          200: '#bfdbfe',
          300: '#93c5fd',
          400: '#60a5fa',
          500: '#3b82f6',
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
        stage: {
          application: '#6366f1',
          contract: '#8b5cf6',
          admission: '#3b82f6',
          nostrification: '#06b6d4',
          residence: '#10b981',
          studying: '#84cc16',
        }
      },
      fontFamily: {
        sans: ['Inter', 'system-ui', 'sans-serif'],
      },
    },
  },
  plugins: [],
}
```

**Update `src/index.css`:**
```css
@tailwind base;
@tailwind components;
@tailwind utilities;

@layer base {
  body {
    @apply bg-neutral-50 text-neutral-900 antialiased;
  }
}
```

### Step 4: Create Folder Structure (5 min)

```bash
mkdir -p src/{components/{ui,layout,dashboard,students,documents,visits,phones},pages,hooks,store,types,utils,data,constants,assets}
```

### Step 5: Create Type Definitions (15 min)

Create these files in `src/types/`:

**`src/types/student.ts`**
**`src/types/document.ts`**
**`src/types/visit.ts`**
**`src/types/phoneNumber.ts`**
**`src/types/common.ts`**

(See IMPLEMENTATION_PLAN.md Phase 2 for full type definitions)

### Step 6: Create Constants (10 min)

**`src/constants/stages.ts`:**
```typescript
export enum StudentStage {
  APPLICATION = 'application',
  CONTRACT_PAYMENT = 'contract_payment',
  UNIVERSITY_ADMISSION = 'university_admission',
  NOSTRIFICATION = 'nostrification',
  RESIDENCE_PERMIT = 'residence_permit',
  ARRIVED_STUDYING = 'arrived_studying'
}

export const STAGE_LABELS: Record<StudentStage, string> = {
  [StudentStage.APPLICATION]: 'Application',
  [StudentStage.CONTRACT_PAYMENT]: 'Contract & Payment',
  [StudentStage.UNIVERSITY_ADMISSION]: 'University Admission',
  [StudentStage.NOSTRIFICATION]: 'Nostrification',
  [StudentStage.RESIDENCE_PERMIT]: 'Residence Permit',
  [StudentStage.ARRIVED_STUDYING]: 'Arrived & Studying',
};

export const STAGE_COLORS: Record<StudentStage, string> = {
  [StudentStage.APPLICATION]: 'bg-indigo-100 text-indigo-700',
  [StudentStage.CONTRACT_PAYMENT]: 'bg-purple-100 text-purple-700',
  [StudentStage.UNIVERSITY_ADMISSION]: 'bg-blue-100 text-blue-700',
  [StudentStage.NOSTRIFICATION]: 'bg-cyan-100 text-cyan-700',
  [StudentStage.RESIDENCE_PERMIT]: 'bg-green-100 text-green-700',
  [StudentStage.ARRIVED_STUDYING]: 'bg-lime-100 text-lime-700',
};
```

### Step 7: Create First Base Components (30 min)

Start with these essential UI components:

**`src/components/ui/Button.tsx`**
**`src/components/ui/Card.tsx`**
**`src/components/ui/Badge.tsx`**

(See component examples in IMPLEMENTATION_PLAN.md Phase 3)

### Step 8: Set Up Routing (15 min)

**`src/App.tsx`:**
```typescript
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import MainLayout from './components/layout/MainLayout';
import Dashboard from './pages/Dashboard';
import StudentList from './pages/StudentList';
import StudentDetail from './pages/StudentDetail';

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<MainLayout />}>
          <Route index element={<Dashboard />} />
          <Route path="students" element={<StudentList />} />
          <Route path="students/:id" element={<StudentDetail />} />
          {/* Add more routes */}
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
```

### Step 9: Create Layout Components (45 min)

**`src/components/layout/Sidebar.tsx`**
**`src/components/layout/TopBar.tsx`**
**`src/components/layout/MainLayout.tsx`**

### Step 10: Create Mock Data (30 min)

**`src/data/mockData.ts`**

Generate realistic data for:
- 50+ students
- Various documents
- Visits
- Phone numbers (for student assignment)
- Curators

### Step 11: Start Building Pages

Now you're ready to build pages in order:
1. Dashboard
2. Student List (with phone number indicator)
3. Student Detail (with integrated phone number tab)
4. Expiring Documents
5. Visits
6. Settings (with Admin-only Phone Numbers Registry)

**Note:** Phone numbers are managed within student profiles, not as a main navigation page.

---

## Development Commands

```bash
# Start dev server
npm run dev

# Build for production
npm run build

# Preview production build
npm run preview

# Lint
npm run lint
```

---

## Recommended VS Code Extensions

- ESLint
- Prettier
- Tailwind CSS IntelliSense
- TypeScript Vue Plugin (Volar)
- Auto Rename Tag
- Path Intellisense

---

## Git Workflow

```bash
# Initialize git
git init

# Create .gitignore
echo "node_modules
dist
.env
.DS_Store" > .gitignore

# First commit
git add .
git commit -m "Initial project setup"

# Create feature branches
git checkout -b feature/dashboard
git checkout -b feature/student-list
# etc.
```

---

## Testing Checklist (Use Throughout Development)

- [ ] Page loads without errors
- [ ] All links work
- [ ] Forms validate correctly
- [ ] Tables sort and filter
- [ ] Modals open and close
- [ ] Responsive on mobile
- [ ] No console errors
- [ ] TypeScript compiles without errors

---

## Daily Progress Tracking

**Day 1:**
- [ ] Project setup
- [ ] Dependencies installed
- [ ] Tailwind configured
- [ ] Folder structure created
- [ ] Types defined

**Day 2:**
- [ ] Base UI components
- [ ] Layout components
- [ ] Routing set up
- [ ] Mock data created

**Day 3-4:**
- [ ] Dashboard page

**Day 5-6:**
- [ ] Student list page
- [ ] Student detail core

...and so on

---

## Tips for Success

1. **Build incrementally** - Don't try to do everything at once
2. **Test frequently** - Check each component as you build it
3. **Commit often** - Small, focused commits
4. **Use TypeScript** - Don't use `any`, define proper types
5. **Reuse components** - If you're copying code, make it a component
6. **Mobile first** - Think about responsive design from the start
7. **Accessibility** - Add aria-labels and keyboard navigation
8. **Ask for feedback** - Show progress to stakeholders early

---

## When You Get Stuck

1. Check IMPLEMENTATION_PLAN.md for detailed guidance
2. Look at similar components you've already built
3. Search Tailwind CSS docs for styling
4. Check React Router docs for navigation issues
5. Use TypeScript errors as guides - they're helpful!

---

**Ready to start? Run the Step 1 command! 🚀**
