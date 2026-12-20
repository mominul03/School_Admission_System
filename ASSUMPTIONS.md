# Assumptions

1. **One class per shift:** A class-and-shift combination is represented as one `SchoolClass` record (for example, `Class 6 - Morning Shift`). This follows the brief's instruction that each shift has independent seat capacity.
2. **Student identity:** No login is required. The student registration identifier is supplied through the `X-Student-Id` request header and stored with each application, as specified.
3. **Reservation duration:** `HOLD_DURATION_SECONDS` controls the hold period and defaults to 600 seconds (10 minutes).
4. **Payment:** The assignment explicitly says a real payment gateway is not required. The confirmation endpoint simulates a successful payment and confirms a valid, unexpired hold.
5. **Duplicate applications:** A student may have at most one active or confirmed application for the same class. Expired and cancelled applications remain in history but do not occupy seats.
6. **Seat availability:** Only unexpired `HELD` and `CONFIRMED` applications occupy seats. PostgreSQL row-level locking on the class record serializes competing reservations for that class.
7. **Persistence:** PostgreSQL data is stored in a named Docker volume so container restarts do not erase admissions.
8. **Administrative access:** The current brief does not define an admin authentication contract. Class creation is exposed through the requested UI/API without inventing a separate authentication protocol.
9. **Local ports:** The API listens on port 8080, the frontend is exposed on port 3000, and PostgreSQL is exposed on port 5432 for local development.
