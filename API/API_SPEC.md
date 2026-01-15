# Swizzl POS API Specification


It documents endpoints, required headers, request/response payloads, error behavior, and special rules enforced by the service.

**Notes / Conventions**
- All requests and responses use `application/json` unless otherwise stated.
- The service forwards many requests to backend data services. Internal storage and schema details are not exposed here.
- The implementation uses `BadRequestException` for many failure modes; clients should treat these as HTTP 400 responses with a JSON body containing the error message.

**Authentication & Session**
- The API exposes both unauthenticated and authenticated endpoints.
- Authenticated endpoints require the header `x-dreamfactory-session-token`. If missing, the service responds with an error (Bad Request with message "Only Authenticated users can access this endpoint!").

**Common Headers**
- `Content-Type: application/json` — expected for request payloads.
- `x-dreamfactory-session-token` — required for authenticated endpoints.
- `X-Dreamfactory-API-Key` — used by some unauthenticated endpoints to authenticate requests forwarded to loyalty DB.

**Common URL mapping for generic endpoints**
- Many authenticated requests map to backend data services; internal paths are not exposed.
- For GET requests, the service accepts common query parameters such as `filter`, `limit`, `fields`, and `related`.

**Global Error Messages**
- `Only Authenticated users can access this endpoint!` — returned when `x-dreamfactory-session-token` is missing.
- `There was an error with this user!` — returned when an error occurs fetching the current session or user info.
- `The user credentials are invalid!` — referenced but not used directly in code paths; illustrates invalid login input.
- `Authentication Failed!` — returned when manager lookup fails during `/login`.

------------------------------------------------------------------
**Endpoints**
------------------------------------------------------------------

**1) POST /login**
- Purpose: Authenticate a manager (dashboard user) against the loyalty DB and create or start an application session.
- Authentication: None (unauthenticated endpoint).
- Required headers: `Content-Type: application/json`.
- Request JSON body:

	{
		"username": "<dashboard_login>",
		"password": "<password>"
	}

Processing details: Credential verification and session provisioning are performed server-side and are not described in this public specification.

Successful response: session object containing a session token and metadata. Example:

  {
	"session_token": "<session_token>",
	"id": "<user_id>"
  }

Failure modes:
- 400: Invalid credentials or missing required fields (e.g., `username`, `password`).

**2) GET /store**, GET /stores, GET /zazu_store**
- Purpose: Return enabled stores.
- Authentication: Unauthenticated endpoint; may require `X-Dreamfactory-API-Key` header.
- Required headers: `X-Dreamfactory-API-Key`, `Content-Type: application/json`.
- Behavior: The handler queries the loyalty DB `zazu_store` table with `filter=(is_enabled=1)` and returns fields: `store_id,code,name,description`.
- Example response (service format):

	{
		"content": {
			"resource": [
				{"store_id": 1, "code": "S1", "name": "Main", "description": ""},
				...
			]
		}
	}

**3) GET /login_manager**
- Purpose: Return enabled and employee managers' `dashboard_login` values.
- Authentication: Unauthenticated (forwards `X-Dreamfactory-API-Key`).
- Required headers: `X-Dreamfactory-API-Key`, `Content-Type: application/json`.
- Behavior: Queries loyalty DB `zazu_manager` with `filter=(is_enabled=1)and(is_employee=1)` and `fields=dashboard_login`.

**4) GET /version**
- Purpose: Return a lightweight status/version object (the implementation sets default flags but does not pull a version from storage).
- Authentication: Unauthenticated.
- Response body (example):

	{
		"ok": true,
		"message": "",
		"status": 0,
		"show_warning": false,
		"show_alert": false,
		"shut_down": false
	}

------------------------------------------------------------------
Authenticated Endpoints & Generic Resource Proxy
------------------------------------------------------------------

Authentication prerequisite for all endpoints below: include header `x-dreamfactory-session-token` in requests.

Before handling authenticated requests, the service:
- Fetches current session from `user/session` and expects no error.
- Fetches current user via `system/user/{id}` and reads `phone` as the `customer_id` for use in operations.

If either session or user fetch returns an error, the handler returns 400 with message `There was an error with this user!`.

**5) POST /logout**
- Purpose: End the current session.
- Authentication: Required (`x-dreamfactory-session-token`).
- Allowed verb: POST only (other verbs will be rejected).
- Behavior: Calls `DELETE user/session` to terminate the session and returns its response.

**6) Generic resource endpoints: /<resource> (authenticated)**
- Purpose: Proxy requests to the loyalty DB `/_table/<resource>` endpoint for common resources (customers, goods, transactions, etc.).
- Allowed verbs: GET and POST. `PUT`, `PATCH`, and `DELETE` are blocked.
- Request mapping:
	- The handler constructs `url = <loyalty_db_service>/_table/<resource>` and forwards headers and parameters from the original request.
	- The handler sets `options['headers'] = $headers` and `options['parameters'] = $params` and calls the underlying API using the appropriate verb.

- Specializations by resource:
	- `zazu_good` (GET/POST): the handler sets `related=zazu_credit_offer_by_good_id` and `fields=good_id,is_enabled,store_is_enabled,card_level_id,is_gift,title,min_credits,credits_cost` by default.
	- `zazu_customer` (GET/POST): enforces `limit=15` (unless explicit `limit=1`) and sets `fields=customer_id,first_name,last_name,phone_mobile,card,credit,is_enabled,card_level_id,vehicle_sign_1,vehicle_sign_2,vehicle_sign_3`.
	- `zazu_transaction` (GET/POST): enforces `limit=15` and sets `fields=transaction_id,credit,request_date,request_time,transaction_date,transaction_time,customer_id` and clears `related`.

- Illegal POST endpoints (the handler blocks these POSTs and treats them as illegal user actions):
	- `zazu_good` (POST)
	- `zazu_manager` (POST)
	- `zazu_credit_offer` (POST)
	- `zazu_store_manager` (POST)
	- `zazu_device` (POST)
	- `zazu_setting` (any verb)
	- `zazu_portal` (any verb)

- Illegal verbs:
	- `PATCH`, `DELETE`, and `PUT` are globally blocked. When blocked:
		- The handler logs a record in `zazu_log` in the loyalty DB with details: Client IP, Proxy IP, Date, Message, Headers and Parameters.
		- The handler deletes the current `user/session` (logs the user out) and returns:

			{
				"illegal": true,
				"message": "The token has been blacklisted: Session terminated."
			}

- Notes on logging: When an illegal action is detected, the service builds a `user_info` JSON string and posts a new `zazu_log` record to the loyalty DB with fields `info` and `datetime`.

**7) Default/Other**
- For any resource not explicitly matched and for allowed verbs (GET/POST), the service proxies the request to `/_table/<resource>` with forwarded headers and parameters.

------------------------------------------------------------------
Examples
------------------------------------------------------------------

1) Login request

POST /login
Headers: `Content-Type: application/json`

Body:

{
	"username": "jdoe",
	"password": "hashed secret"
}

Possible responses:
	- Success: session object with `session_token`.
- Failure: 400 with message `Authentication Failed!`

2) Fetch stores

GET /store
Headers: `X-Dreamfactory-API-Key: <key>`, `Content-Type: application/json`

Response: list of stores with `store_id`, `code`, `name`, `description`.

3) Get customers (authenticated)

GET /zazu_customer
Headers: `x-dreamfactory-session-token: <token>`, `Content-Type: application/json`
Query params: optional `filter`, `limit`, `fields` per documented client parameters.

Response: array of customer objects with selected fields.

------------------------------------------------------------------
Status Codes & Error Behavior
------------------------------------------------------------------
- 200 OK — Successful requests return the requested resource or result.
- 400 Bad Request — Many failure modes are surfaced as BadRequestException (missing parameters, authentication failures, user fetch errors, invalid resource name, illegal verbs or endpoints).
- When the request is blocked due to illegal verb or illegal POST endpoint, the response is a JSON object: `{"illegal": true, "message": "The token has been blacklisted: Session terminated."}` and the session is removed.

------------------------------------------------------------------
Security Notes & Implementation Details
------------------------------------------------------------------
- Password hashing in `/login` is done server-side using a secret `hash_salt` and multiple rounds of SHA-512 and SHA-256 before comparing to values stored in the loyalty DB.
- The service performs internal account handling and backend operations; these implementation details are not disclosed in this public specification.

------------------------------------------------------------------
Appendix — Quick reference
------------------------------------------------------------------
- Unauthenticated endpoints:
	- POST /login
	- GET /store, /stores, /zazu_store
	- GET /login_manager
	- GET /version
- Authenticated endpoints (require `x-dreamfactory-session-token`):
	- POST /logout
	- GET/POST /<resource> proxied to loyalty DB `/_table/<resource>` (special handling for `zazu_good`, `zazu_customer`, `zazu_transaction`)
- Forbidden verbs: `PATCH`, `DELETE`, `PUT` — these will log, terminate session, and return an `illegal` response.
