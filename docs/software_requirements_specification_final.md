# Overview

This final Software Requirements Specification (SRS) describes LandscapingPro, the CIS 641 project by Mohamed Rayene Sassi. It follows one landscaping request from a customer's first visit to the owner's completion of the job. It defines what a user can observe in the delivered ASP.NET Core MVC application, how a landscaping company could adopt it, and how the earlier design diagrams relate to the final requirements.

# Software Requirements

Functional requirements (FR) describe actions and outcomes. Non-functional requirements (NFR) define measurable qualities and constraints. The first four IDs in each group retain the subject of the midterm requirement. The catalog now appears on the home page. All customer and owner interactions below take place in the application.

## Functional Requirements

### Service catalog and request intake

| ID | Requirement |
| --- | --- |
| FR1 | The public catalog shall display the name, description, and starting price of each active service. |
| FR2 | The system shall save a signed-in customer's request for one active service with a property address, project description, and future preferred date and time. |
| FR5 | A visitor shall be able to create a customer account with a valid, unused email address and a password of 8 to 128 characters. |
| FR6 | A customer shall see each submitted request under **My requests**, with a request number and an initial status of **Pending**. |
| FR7 | The owner shall be able to add a service and edit its name, description, and starting price in **Manage services**. |
| FR8 | When the owner hides a service, the system shall remove it from the public catalog and retain existing requests for that service. |
| FR9 | A public GET request to `/api/services` shall return each active service's ID, name, description, and starting price as JSON. |

### Quotes, appointments, and completed work

| ID | Requirement |
| --- | --- |
| FR3 | The owner shall be able to send a quote for a pending request by entering a price from $0.01 to $1,000,000 and optional notes. Sending it shall change the status to **Quoted**. |
| FR4 | The owner shall be able to schedule an accepted quote by entering a future local start time and a duration of 1 to 1,440 minutes. Saving shall change its status to **Scheduled**. |
| FR10 | The owner's dashboard shall show the customer email, selected service, address, project description, preferred time, and status for each submitted request. |
| FR11 | After a quote is sent, the customer shall see its price and any owner notes on the corresponding request. |
| FR12 | Accepting a quoted request shall change its status to **Accepted** and make it available for owner scheduling. |
| FR13 | Declining a quoted request shall change its status to **Declined** and close the scheduling path for that request. |
| FR14 | After scheduling, the customer shall see the confirmed start time and duration alongside the originally requested time. |
| FR15 | Marking a scheduled job complete shall change its status to **Completed** on both the owner dashboard and the customer's request history. |

## Non-Functional Requirements

### Access control and record integrity

| ID | Requirement |
| --- | --- |
| NFR1 | The database shall store a salted password hash for each account. Registering two accounts with the same password shall produce different stored hashes. |
| NFR5 | A signed-in customer shall receive HTTP 403 when attempting to open the owner dashboard. |
| NFR6 | A customer's request list shall contain only records associated with that customer's account ID. |
| NFR7 | Submitting a quote decision under a different customer's account shall leave the targeted request unchanged. |
| NFR8 | The application shall reject a state-changing MVC form submission that lacks a valid anti-forgery token before saving any changes. |
| NFR9 | If two decisions are submitted for the same quoted request, only the first successful decision shall update its status. |

### Usability, response time, and persistence

| ID | Requirement |
| --- | --- |
| NFR2 | At least 95% of 100 catalog page requests shall receive the complete HTML response within three seconds with 20 concurrent clients on localhost, a warmed-up Release build, and the three seeded services. |
| NFR3 | The home page, including its service catalog, and the quote request form shall fit viewport widths of 375, 768, and 1,440 CSS pixels without horizontal scrolling. |
| NFR4 | If a customer submits a past preferred date, the form shall display a validation message and preserve the entered address and project description. |
| NFR10 | After the application stops and restarts using the same database file, a scheduled request shall retain its status, agreed price, confirmed time, and duration. |
| NFR11 | The quote request form shall provide a visible text label associated with each address, project description, and preferred-time input. |

# Change management plan

1. **Prepare the catalog and agree on who owns each step.** Before the pilot, the owner and office coordinator will compare the three sample services with the company's actual offerings. The owner will enter current starting prices, hide sample services the company does not offer, and check the public catalog. They will agree that the customer's preferred time is a request and that only the owner can confirm a visit. The coordinator will use this distinction when answering customer calls.

2. **Practice both outcomes with sample accounts.** The project maintainer will run a short session using a customer window and a separate owner window. The owner will price two sample requests. The coordinator, acting as the customer, will accept one and decline the other. The owner will schedule the accepted request and complete the job. Training is complete when both participants can repeat the exercise independently, locate the confirmed time, and explain why the declined request cannot be scheduled. The README walkthrough will remain available for later training.

3. **Pilot the system alongside the crew calendar.** For the first week, the owner will pilot one service with a small group of customers. The office coordinator will check crew availability in the existing calendar before the owner confirms a visit. The coordinator will then copy the request number, address, start time, and duration into the calendar and compare both records at the end of each day. Customers will be told to sign in to **My requests** for the quote or appointment. This procedure accounts for the MVP's manual calendar handoff and in-app updates.

4. **Resolve issues with a repeatable check.** The coordinator will record the request number, user role, steps taken, expected result, and actual result in an issue log. The maintainer will reproduce each issue with sample data and re-run the affected workflow after a fix. The person who reported it will confirm the result before the issue is closed. If a quote or scheduling error blocks work, the owner will pause new pilot bookings, record them in the existing calendar, and reconcile those entries before resuming.

5. **Review the pilot and decide whether to expand.** At the end of the week, the owner will compare every accepted pilot request with the crew calendar and ask customers whether they could find their quote and confirmed time. Expansion requires matching appointments, successful completion of both training scenarios, and resolution of all blocking issues. Before handling real customer records beyond the pilot, the maintainer and owner will agree on hosting, individual staff access, backups, and a tested restore procedure. The academic build uses a local database and a development-only demo login.

# Traceability links

The tables map the original diagram labels to final requirement IDs. The class diagrams describe the business concepts. In the MVP, Customer and Service are separate entities, while ServiceRequest holds the quote, appointment, and completion data.

## Use Case Diagram Traceability

Source: [Customer and administrator use cases](../artifacts/use-cases.webp).

| Artifact ID | Use case | Requirement IDs |
| --- | --- | --- |
| UC1 | Customer — View Services | FR1 |
| UC2 | Customer — Request Quote | FR2, FR5, FR6, NFR4 |
| UC3 | Customer — View Quote | FR11, NFR6 |
| UC4 | Customer — Accept Quote | FR12, NFR7, NFR9 |
| UC5 | Customer — View Appointment | FR14 |
| UC6 | Admin — Manage Services | FR7, FR8 |
| UC7 | Admin — Manage Quote Requests | FR10, NFR5 |
| UC8 | Admin — Create Quote | FR3 |
| UC9 | Admin — Manage Appointments | FR4, FR14 |
| UC10 | Admin — Manage Jobs | FR15 |

## Class Diagram Traceability

Sources: [class overview, contracts, and completed-visit object diagram](../artifacts/LandscapingPro_Class_Diagrams.pdf) and [detailed intake and fulfillment diagrams, contracts, and object examples](../artifacts/LandscapingPro_HW5.pdf).

| Artifact name | Representation in the final application | Requirement IDs |
| --- | --- | --- |
| Customer | Account email, password hash, and ownership of requests | FR5, NFR1, NFR6 |
| Property (detailed intake diagram) | The property address is captured on each request | FR2, FR10 |
| Service | Catalog entry, starting price, and visibility | FR1, FR7, FR8 |
| QuoteRequest | ServiceRequest stores the selected service, site, preferred time, and progress | FR2, FR6, FR10 |
| Quote | Price, notes, and the customer's decision on the request | FR3, FR11, FR12, FR13 |
| Appointment | Confirmed time and duration on an accepted request | FR4, FR14, NFR10 |
| Job | A scheduled request can be marked completed | FR15 |
| Completed-visit and per-class object diagrams | Example records illustrate ownership, pricing, booking, and completion | FR2, FR3, FR4, FR14, FR15 |

The earlier contracts also explored profile editing, saved properties, rescheduling, and separate in-progress job records. The delivered workflow goes directly from Scheduled to Completed. It keeps the customer's preferred time and the owner's confirmed time as separate fields.

## Activity Diagram Traceability

| Artifact ID | Activity and decision | Requirement IDs |
| --- | --- | --- |
| AD1 | [Customer quote activity](../artifacts/customer-activity.png) — browse, select a service, enter details, submit, then accept or decline the offer | FR1, FR2, FR6, FR11, FR12, FR13 |
| AD2 | [Owner fulfillment activity](../artifacts/owner-activity.png) — review the request, send a price, close the declined path or schedule and complete accepted work | FR3, FR4, FR10, FR12, FR13, FR15 |

### Requirements without a matching diagram

TBD identifies a missing diagram link. These requirements can be checked directly against the running application.

| Requirement | Diagram link | Verification |
| --- | --- | --- |
| FR9 | TBD | Compare the JSON catalog with active and hidden services. |
| NFR2 | TBD | Time 100 local HTTP requests using the conditions specified above. |
| NFR3 | TBD | Compare document width with viewport width on both pages at all three sizes. |
| NFR8 | TBD | Submit a form without its token and confirm that the database record is unchanged. |
| NFR11 | TBD | Inspect the quote form and match each visible label to its input ID. |

# Software Artifacts

| Artifact | Purpose |
| --- | --- |
| [Original proposal](proposal-template.md) and [project description](project-description.pdf) | Original business need, intended users, and proposed scope |
| [Midterm SRS](software_requirements_specification.md) | Earlier functional and non-functional requirements |
| [Use case diagram](../artifacts/use-cases.webp) | Customer and owner responsibilities |
| [Customer activity](../artifacts/customer-activity.png) and [owner activity](../artifacts/owner-activity.png) | Decisions and steps in the service workflow |
| [Class diagram and completed visit](../artifacts/LandscapingPro_Class_Diagrams.pdf) | Domain relationships, method contracts, and sample objects |
| [Detailed class and object diagrams](../artifacts/LandscapingPro_HW5.pdf) | Request intake and fulfillment models with worked examples |
| [Application source](../src/LandscapingPro/) and [installation guide](../README.md) | Implementation and steps for reproducing the workflow |
