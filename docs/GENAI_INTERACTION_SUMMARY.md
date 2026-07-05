# Generative AI Interaction Summary

## Objective

This document summarizes how Generative AI was used during the project, with emphasis on key prompts, decision points, validation steps, and human oversight.

## 1. Interaction Strategy

The AI was used as an implementation copilot, not as an autopilot. The workflow followed a recurring loop:

1. Clarify requirement or constraint.
2. Generate a focused implementation slice.
3. Validate with tests/build/manual checks.
4. Refine based on findings and UI/UX feedback.

This approach reduced rework and kept the scope aligned with the interview exercise.

## 2. High-Impact Prompt Themes

The most effective prompts shared three characteristics:

- They were specific about stack and constraints.
- They requested concrete outputs (files, endpoints, tests, docs).
- They forced validation before moving forward.

Representative prompt themes used in this project:

- "Read the document in docs and create a plan."
- "Stack is .NET 10, Angular, SQLite."
- "All file outputs must be in English."
- "Start execution of the plan now."
- "Validate each code slice with unit tests before continuing."
- "Integrate Angular with the API and add seed data."
- "Refine UI behavior: remove demo section, remove login/tasks top buttons, keep tasks protected, improve layout."
- "Delete must open confirmation modal, edit must focus the form."
- "Task list must refresh after create/update/delete."

## 3. Key Decision Points and Why They Were Taken

### A. Architecture and Delivery Scope

Decision:

- Use a Clean Architecture-inspired structure with Domain, Application, Infrastructure, API, and Tests.

Why:

- It directly supports separation of concerns requested in the exercise.
- It improves testability and code review clarity.

### B. Iterative Backend Delivery

Decision:

- Implement backend in vertical slices (`GET`, `GET by id`, `POST`, `PUT`, `DELETE`) with tests after each slice.

Why:

- It enforces correctness early.
- It aligns with TDD preference and avoids late integration failures.

### C. Authentication and Ownership Rules

Decision:

- Add JWT authentication and enforce user-scoped task access.

Why:

- The requirement explicitly requests authenticated/unauthenticated endpoints.
- Task ownership must be tied to the logged-in user, not client-provided identity.

### D. Seeded Demo Flow

Decision:

- Seed one demo user and demo tasks at startup.

Why:

- It enables immediate demonstration for interview presentation.
- It reduces setup friction for evaluators.

### E. Frontend Integration Pattern

Decision:

- Use dedicated API services, auth store, HTTP interceptor, and route guard.

Why:

- Keeps networking/auth concerns isolated.
- Makes UI behavior predictable and easier to test.

### F. UX Refinements from Feedback

Decision:

- Remove non-essential highlighted text and demo account card from login UI.
- Remove top navigation buttons for login/tasks.
- Keep sign-out as the explicit path back to login.
- Add delete confirmation modal.
- Focus form when editing.
- Reload task list from API after create/update/delete.

Why:

- User requested a more professional and task-focused UI.
- These changes improve safety, usability, and data consistency.

## 4. Validation and Quality Gates

Validation was consistently performed at each stage:

- Backend unit tests after each API slice.
- Frontend unit tests after component/service changes.
- Frontend production build checks.
- Manual API validation for seeded login and protected task retrieval.

Practical result:

- Defects were identified and corrected immediately (compile issues, template leftovers, test incompatibilities, null principal edge case).

## 5. Human Oversight vs AI-Generated Output

AI-assisted outputs were accepted only after explicit verification. The human role remained critical in:

- Locking business and stack decisions.
- Choosing delivery priorities.
- Reviewing generated behavior against requirements.
- Driving UI/UX direction and refinement.

## 6. Key Lessons Learned

- Prompt precision drives output quality.
- Enforcing test gates after each slice prevents unstable progress.
- AI is highly effective for scaffolding and refactoring when bounded by clear constraints.
- Real value comes from combining AI speed with strict validation and human judgment.
