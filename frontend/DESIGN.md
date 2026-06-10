# Frontend Design — SpendGuard

## Overview

The SpendGuard frontend is a modern, responsive dashboard built with Next.js 14, React 19, and Tailwind CSS. It provides an intuitive interface for tracking spending limits and visualizing budget status.

## Design Philosophy

- **Dark Mode**: Professional dark theme for reduced eye strain
- **Responsive**: Optimized for 1024px tablets and all screen sizes
- **Accessible**: Clear visual hierarchy and semantic HTML
- **Interactive**: Smooth animations and immediate feedback
- **Minimal**: Clean, distraction-free interface focused on core features

## Layout & Responsive Design

### Breakpoints
- **Mobile** (< 640px): Single column, touch-friendly spacing
- **Tablet** (640px - 1024px): 2-column grid for stats
- **Desktop** (> 1024px): 4-column stats grid, comfortable spacing

### Max Width Container
- Default: 1024px max-width for optimal readability at 1024px viewport
- Scales perfectly on larger screens
- Maintains consistent spacing on smaller screens

## Color Palette

```
Background:  #0f1117  (Dark navy)
Surface:     #1a1d27  (Slightly lighter)
Surface-2:   #222536  (Input background)
Border:      #2e3148  (Subtle dividers)
Text:        #eef0f7  (Primary text)
Muted:       #7c83a8  (Secondary text)
Accent:      #6366f1  (Interactive elements - Indigo)

Status Colors:
  On Track:  #22c55e  (Green)
  Warning:   #f59e0b  (Amber)
  Exceeded:  #ef4444  (Red)
```

## Components

### 1. Header Section
- **Logo + Title**: "🛡️ SpendGuard" with subtitle
- **New Limit Button**: Sticky positioning, accessible from any scroll position
- Responsive: Stacks vertically on mobile

### 2. Statistics Dashboard
- **4-Column Grid** on desktop:
  - On Track count
  - Warning count
  - Exceeded count
  - Total spending used
- **Responsive Grid**: 1 column mobile, 2 columns tablet, 4 desktop
- Shows only when data is loaded and limits exist

### 3. Summary Cards
- **Header**: Category name + Period (monthly/weekly) + Status badge
- **Progress Bar**: Visual representation with percentage markers (0%, current, 100%)
- **Amount Grid**: Shows Used / Remaining / Limit in 3-column layout
- **Expandable Details**: Click to reveal transaction history
- **Hover Effects**: Subtle shadow and background changes
- **Responsive**: Full-width on mobile, maintains readability

### 4. Status Badge
- **Visual Indicators**:
  - ✓ On Track (Green with border)
  - ! Warning (Amber with border)
  - ✕ Exceeded (Red with border)
- **Styling**: Gradient backgrounds with icon support

### 5. Transaction List
- **Scrollable**: Max-height 256px with overflow-y-auto
- **Hover States**: Subtle background highlight
- **Date Format**: "9 Jun 2026" - localized to Nigeria
- **Amount**: Right-aligned monospace font for easy scanning
- **Visual Feedback**: Shows count badge next to "Recent Transactions"

### 6. Create Limit Modal
- **Backdrop**: Dark overlay with blur effect
- **Form Fields**:
  - Category dropdown (auto-excludes existing limits)
  - Amount input with placeholder
  - Period toggle buttons (monthly/weekly)
- **Validation**: Client-side validation with error messages
- **States**: Loading state with "Creating..." button text
- **Responsive**: Full mobile width, centered, max-width 448px

### 7. Empty State
- **Icon**: 📊 emoji
- **Message**: Friendly copy encouraging user to create first limit
- **Visual**: Centered card with adequate whitespace

## Key Features

### Dark Theme with Gradient Accents
- Progress bars use CSS gradients for visual depth
- Status colors have subtle transparency and borders for emphasis
- Smooth transitions between states

### Micro-interactions
- Button hover effects with shadow elevation
- Smooth progress bar width transitions (700ms duration)
- Card border color changes on expand
- Chevron rotation animation on expand/collapse
- Modal backdrop blur on open

### Typography
- **Heading (H1)**: 30px, bold
- **Card Title**: 18px, bold
- **Labels**: 12px, uppercase, tracked
- **Body**: 14px, default
- **Meta**: 12px, muted color
- **Monospace**: Used for amounts (better scannability)

### Spacing
- **Padding**: 6px, 12px, 16px, 20px, 24px, 32px system
- **Gaps**: Consistent spacing between elements
- **Border Radius**: 8px (cards), 12px (buttons/modals)

## Technical Implementation

### State Management
- React `useState` for local UI state (modal, expanded cards)
- `useCallback` for API fetch optimization
- `useEffect` for data loading on mount

### Data Fetching
- `/api/limit-summary` - Main dashboard data with status calculation
- `/api/limits` - POST endpoint for creating new limits
- Graceful error handling with console logging

### Performance
- Lazy loading placeholders while fetching
- Optimized re-renders with proper dependency arrays
- CSS-based animations (no JavaScript animation libraries)

### Accessibility
- Semantic HTML structure
- Proper heading hierarchy
- Focus states on interactive elements
- Color contrast meets WCAG standards
- Touch-friendly button sizing (min 44px)

## Responsive at 1024px

The design is specifically optimized for 1024px width:
- Stats grid uses 4 columns (250px each)
- Card details grid uses 3 columns
- Modal fits comfortably with left/right padding
- Transaction list scrolls cleanly
- Text remains readable without overflow
- All interactive elements are properly spaced

### Testing Checklist for 1024px
✓ Header layout looks balanced  
✓ Stats grid displays all 4 items in one row  
✓ Cards expand/collapse without layout shift  
✓ Modal closes properly on mobile  
✓ Transaction list is scrollable  
✓ No horizontal scrollbar appears  
✓ Typography is readable  
✓ Touch targets are 44px+ on mobile  

## Browser Support
- Modern browsers (Chrome, Firefox, Safari, Edge)
- CSS Grid and Flexbox support required
- CSS custom properties for theming
- Next.js 14 with React 19 runtime

## Future Enhancements
- Multi-limit-per-category support
- Date range filtering for activities
- Export to CSV functionality
- Dark/light theme toggle
- Custom category colors
- Budget trending charts
- Push notifications for threshold alerts
