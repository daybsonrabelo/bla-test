# User Story

## Primary User Story

As an authenticated user, I want to manage my tasks so that I can keep track of what needs to be done, its deadline, and its current status in one place.

## Context

This user story is the foundation for the technical exercise. It supports the required CRUD functionality, user authentication, and the relationship between users and tasks.

## Functional Implications

- A user must be able to register.
- A user must be able to log in.
- A user must be able to create tasks.
- A user must be able to view their tasks.
- A user must be able to update tasks.
- A user must be able to delete tasks.
- Tasks must be associated with the authenticated user.

## Suggested Acceptance Criteria

- Given a valid new user, the system allows registration.
- Given valid credentials, the system allows login and returns an authenticated session or token.
- Given an authenticated user, the system allows task creation with title, description, status, and due date.
- Given an authenticated user, the system returns only that user's tasks.
- Given an authenticated user, the system allows updating an existing task.
- Given an authenticated user, the system allows deleting an existing task.