# Solution brief

**Problem:** Fleet managers need a consolidated view of vessel assets, maintenance schedules and dry-dock priorities.

**Solution:** A C# console application that validates synthetic CSV data, maintains entity relationships in generic repositories, produces four LINQ reports and exports them asynchronously to JSON and CSV.

**Scope:** 15 vessels, 30 equipment records, 60 jobs; in-memory storage; no external infrastructure.

**Design:** OOP inheritance and encapsulation, repository abstraction, constructor injection, separate import/report/export services, records and custom exceptions.

**Acceptance:** Valid dataset imports without rejection; all four reports are produced; eight export files are generated; invalid records are rejected without stopping valid imports. Local verification output is the evidence of execution.

**Limitations:** Simple CSV input parser; no persistence, authentication or UI. Dry-dock threshold is a lab rule.
