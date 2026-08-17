sim_cleaning_manager v1.0.6

Base: v1.0.5

This release adds signup UI, authenticated customer/order CRUD entry points, responsive CollectionView-based customer/order lists, and session-aware shell navigation.

Backend routes configured in Constants/ApiConfig.cs:
- POST /auth/login
- GET /auth/me
- POST /auth/signup
- GET/POST /customers
- GET/POST /orders

The signup/customer/order route shapes are centralized so they can be changed in one place if the backend contract differs.
