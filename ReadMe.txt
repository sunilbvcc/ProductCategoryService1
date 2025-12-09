# ProductCategoryService API

## Overview
A simple API to manage Products and Categories using ASP.NET Core and Entity Framework Core.

### Features
- Create, read, update, and delete products and categories
- Entity relationships with proper validation
- In-memory or SQLite database support
- Error handling and validation on API endpoints

---

API Endpoints
Categories
Method	URL	Request Body	Response	Description
POST	/api/categories	{ "name": "Stationary", "description": "Office supplies" }	201 Created	Create a new category
GET	/api/categories	N/A	200 OK	Get all categories
GET	/api/categories/{id}	N/A	200 OK	Get a category by ID
PUT	/api/categories/{id}	{ "name": "Updated", "description": "Updated desc" }	204 No Content	Update a category
DELETE	/api/categories/{id}	N/A	204 No Content	Delete a category (fails if products exist)
Products
Method	URL	Request Body	Response	Description
POST	/api/products	{ "name": "Pen", "price": 10.0, "categoryId": "GUID" }	201 Created	Create a new product
GET	/api/products	N/A	200 OK	Get all products
GET	/api/products/{id}	N/A	200 OK	Get a product by ID
PUT	/api/products/{id}	{ "name": "Updated Pen", "price": 12.5, "categoryId": "GUID" }	204 No Content	Update a product
DELETE	/api/products/{id}	N/A	204 No Content	Delete a product
Validation & Error Handling

Required fields are validated automatically ([Required] attribute)

Price must be greater than 0 ([Range(0.01, double.MaxValue)])

Returns 400 Bad Request for invalid data

Returns 404 Not Found if entity doesn’t exist

Prevents cycles in JSON serialization for nested objects


## Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/your-repo/ProductCategoryService.git
   cd ProductCategoryService


