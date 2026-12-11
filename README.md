# 🎓 EduHub — AI-Powered E-Learning Platform

**Learn. Teach. Grow.**

EduHub is a full-stack e-learning platform developed as a graduation project for the **Digital Egypt Pioneers Initiative (DEPI)**.

The platform provides an integrated digital learning environment that connects students, instructors, and administrators. It combines structured online courses, AI-powered learning assistance, automated assessments, secure online payments, and verifiable digital certificates within a single system.

## 📌 Problem Statement

Traditional online learning experiences face several challenges:

- Fragmented educational content across multiple platforms.
- Limited personalized learning assistance.
- Difficulty tracking learning progress and evaluating student performance.
- Lack of effective course quality control.
- Challenges in verifying educational certificates.

EduHub aims to address these challenges by providing a centralized, interactive, and intelligent learning platform.

## 🎯 Project Objectives

- Provide an accessible and user-friendly learning environment.
- Enable instructors to create, organize, and manage educational content.
- Enhance the learning experience through artificial intelligence.
- Support secure course enrollment and online payments.
- Track student progress and evaluate learning outcomes.
- Generate verifiable digital certificates.
- Provide administrators with comprehensive platform management tools.
- Build a maintainable and extensible software architecture.

## ✨ Key Features

### 👨‍🎓 Student Features

- User registration and authentication.
- Course browsing, searching, filtering, and enrollment.
- Structured learning through modules and lessons.
- Learning progress tracking.
- Interactive quizzes and automated assessments.
- Personal notes and bookmarks.
- Course ratings and reviews.
- AI-powered learning assistance.
- Downloadable and verifiable PDF certificates.

### 👨‍🏫 Instructor Features

- Course creation and management.
- Module and lesson management.
- Educational media uploads.
- Quiz creation and management.
- Course submission for administrative approval.
- Student performance tracking.

### 🛡️ Administrator Features

- Centralized administration dashboard.
- User management.
- Course approval and rejection.
- Category and subcategory management.
- Promotional coupon management.
- Platform analytics.
- Platform settings management.

### 🤖 Artificial Intelligence

EduHub integrates Google Gemini to enhance the learning experience through:

- AI-generated lesson summaries.
- Context-aware course assistance.
- Platform support chatbot.
- AI usage monitoring and access controls.

### 💳 Payments and Certification

- Stripe Checkout integration.
- Promotional discounts and coupons.
- Payment verification through webhooks.
- Duplicate payment event handling.
- Automated PDF certificate generation.
- Public certificate verification.

## 🛠️ Technology Stack

| Category | Technologies |
|---|---|
| Programming Language | C# |
| Backend | ASP.NET Core Web API, .NET 10 |
| Frontend | ASP.NET Core MVC, Razor Views, HTML, CSS, JavaScript |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT, Refresh Tokens |
| Artificial Intelligence | Google Gemini |
| Cloud Storage | Azure Blob Storage |
| Payment Gateway | Stripe |
| PDF Generation | QuestPDF |
| API Documentation | Swagger / OpenAPI |
| Logging | Serilog |
| Testing | xUnit |
| Continuous Integration | GitHub Actions |
| Version Control | Git & GitHub |

## 🏗️ Software Architecture

EduHub follows Clean Architecture principles to promote separation of concerns, maintainability, and testability.

The solution is organized into seven projects:

| Project | Responsibility |
|---|---|
| EduHub.Web | MVC application and user interface |
| EduHubAPI | REST API endpoints and request handling |
| EduHub.Application | Application contracts, interfaces, and DTOs |
| EduHub.Domain | Core domain entities and enumerations |
| EduHub.Infrastructure | Data persistence and external service integrations |
| EduHub.UnitTests | Unit testing |
| EduHub.IntegrationTests | Integration testing |

## 📂 Repository Structure

- **Implementation/** — Application source code and automated tests.
- **Database/** — Database design and related resources.
- **Documentation/** — Software requirements and project documentation.
- **Diagrams/** — System architecture and modeling diagrams.
- **.github/workflows/** — Continuous integration configuration.

## 🔐 Security

EduHub incorporates several security mechanisms, including:

- JWT-based authentication.
- Role-based authorization.
- Resource ownership and enrollment validation.
- Server-side payment validation.
- Payment webhook verification.
- AI access and usage controls.

## 🧪 Testing and Quality Assurance

The project includes unit and integration test projects designed to validate business logic, API functionality, and interactions between system components.

GitHub Actions is configured to automate dependency restoration, application builds, and test execution.

## 📦 Project Deliverables

- Full-stack e-learning web application.
- RESTful backend API.
- Relational database design.
- AI-powered learning features.
- Online payment integration.
- Digital certificate generation and verification.
- Software Requirements Specification (SRS).
- UML and system architecture diagrams.
- Automated test projects.
- Continuous integration workflow.

## 🚀 Future Enhancements

- Native mobile application.
- Live learning sessions.
- Subscription-based learning plans.
- Enhanced learning recommendations.
- Advanced analytics and reporting.
- Further performance optimization and scalability improvements.

## 👥 Development Team

| Team Member | Role |
|---|---|
| **Omar Abdelsamad Hassan** | **Team Leader & Developer** |
| Youssef Mostafa Salah | Developer |
| Ammar Hany Mahdy | Developer |
| Abdullah Mohamed Abdelmawgood | Developer |
| Mina Magdy Hanna | Developer |

## 🎓 Acknowledgments

This project was developed as part of the **Digital Egypt Pioneers Initiative (DEPI)**, applying software engineering principles and modern full-stack development technologies to address real-world educational challenges.

---

**EduHub — Empowering education through technology.**
