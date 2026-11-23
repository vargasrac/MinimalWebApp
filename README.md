GET /Mood
GET /Health
GET /Version

{
  "openapi": "3.1.1",
  "info": {
    "title": "MinimalWebApp | v1",
    "version": "1.0.0"
  },
  "servers": [
    {
      "url": "https://localhost:7105/"
    }
  ],
  "paths": {
    "/health": {
      "get": {
        "tags": [
          "Health"
        ],
        "responses": {
          "200": {
            "description": "OK"
          }
        }
      }
    },
    "/Mood": {
      "get": {
        "tags": [
          "Mood"
        ],
        "operationId": "GetMood",
        "responses": {
          "200": {
            "description": "OK"
          }
        }
      }
    },
    "/version": {
      "get": {
        "tags": [
          "Version"
        ],
        "responses": {
          "200": {
            "description": "OK"
          }
        }
      }
    }
  },
  "tags": [
    {
      "name": "Health"
    },
    {
      "name": "Mood"
    },
    {
      "name": "Version"
    }
  ]
}
