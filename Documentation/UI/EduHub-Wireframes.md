# EduHub — Detailed Wireframes & Mockups

This document describes six detailed desktop wireframes. Each screen follows the same application shell: left navigation, top utility bar, page heading, and a content area made from reusable cards and tables.

## Screen 1 — Student overview
**Purpose:** Give the learner a clear snapshot of activity and an obvious next step.

**Layout**
- Left navigation: Overview, Explore courses, My learning, Quizzes, Certificates, Instructor Studio.
- Top utility bar: breadcrumb, search, notifications, and profile.
- Welcome area: personalized greeting, short supporting message, and Explore Courses action.
- Hero banner: learning encouragement and Continue Learning action.
- KPI row: courses in progress, learning hours, completed lessons, certificates earned.
- Main content row:
  - Continue Learning panel with course thumbnails, instructor names, completion bars, lesson counts, and continue actions.
  - Weekly Learning Activity panel with seven-day chart, total hours, and weekly goal reminder.

**Primary action:** Continue learning.

![Student overview](01-Student-Overview-Wireframe.png)

## Screen 2 — Course catalog
**Purpose:** Help learners discover and compare available courses.

**Layout**
- Page heading and available course count.
- Full-width search field for course, topic, or instructor.
- Category filter chips: All Courses, Design, Development, Business, Marketing.
- Three-column course card grid.
- Each card contains a visual course banner, category, title, instructor, level, lesson count, duration, rating, price/free label, and View Course action.

**Primary action:** View course.

![Course catalog](02-Course-Catalog-Wireframe.png)

## Screen 3 — My learning
**Purpose:** Make in-progress learning and recent achievements easy to track.

**Layout**
- Three summary cards: total learning time, completed lessons, active courses.
- Active Courses panel with one row per course:
  - course thumbnail and title,
  - instructor and last-opened time,
  - progress bar and percentage,
  - remaining lesson count,
  - Continue action.
- Recently Completed panel with lesson name, parent course, completion date, and completion status.

**Primary action:** Continue a course.

![My learning](03-My-Learning-Wireframe.png)

## Screen 4 — Quizzes & assessments
**Purpose:** Let learners find assessments and review previous attempts.

**Layout**
- Page heading and average score summary.
- Available Quizzes panel:
  - course/category label,
  - quiz title and short description,
  - duration,
  - number of questions,
  - passing score,
  - Start Quiz action.
- Recent Attempts table with quiz name, date, score, and status.
- Practice Tip panel with recommended practice time and short learning advice.

**Primary action:** Start quiz.

![Quizzes](04-Quizzes-Wireframe.png)

## Screen 5 — Certificates
**Purpose:** Present earned achievements clearly and provide a path to the certificate file.

**Layout**
- Page heading and certificate count.
- Achievement banner with a short motivational message and Explore Courses action.
- Certificate collection in a three-column grid.
- Each certificate card contains a certificate preview, course name, issue date, and download control.

**Primary action:** Download certificate.

![Certificates](05-Certificates-Wireframe.png)

## Screen 6 — Instructor studio
**Purpose:** Give instructors a concise view of their course portfolio and performance.

**Layout**
- Page heading and Create Course action.
- KPI cards: total learners, published courses, average rating, completion rate.
- Course Performance table with course name/category, learner count, rating, publication status, and Manage action.
- Performance period label.

**Primary action:** Create a course or manage a course.

![Instructor studio](06-Instructor-Studio-Wireframe.png)

## Shared interaction and responsive rules
- Keep the left navigation and top utility bar consistent across screens.
- Clearly distinguish the primary action from secondary actions.
- Pair progress bars with numeric percentages.
- Pair status colors with readable text labels.
- On tablet and mobile widths, collapse the side navigation and stack cards into one column.
- Keep tables horizontally scrollable or convert rows to stacked cards on narrow screens.
- Provide visible keyboard focus and descriptive labels for icon-only controls.

## Scope
These are detailed design wireframes and mockups for documentation. They describe the intended UI structure and content hierarchy; they do not claim that all controls are connected to live backend behavior.
