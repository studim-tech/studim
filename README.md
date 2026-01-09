# Studim API


Run without cache \
``
docker compose -f docker-compose.dev.yaml up --build --force-recreate --renew-anon-volumes
``

## API Endpoints

| Endpoint | Policy           |
|----------|------------------|
| `GET /auth/google/login` | Anonymous        |
| `GET /auth/google/callback` | Anonymous        |
| `POST /auth/logout` | Authenticated    |
| `GET /users/me` | CuratorOrStudent |
| `POST /students/me` | StudentOnly      |
| `GET /students/me` | StudentOnly      |
| `PUT /students/me` | Authenticated    |
| `GET /students/me/statuses/next` | StudentOnly      |
| `GET /students/me/statuses/history` | StudentOnly      |
| `GET /students` | CuratorOnly      |
| `GET /students/{id}` | CuratorOnly      |
| `PUT /students/{id}` | CuratorOnly      |
| `PATCH /students/{studentId}/statuses` | CuratorOnly      |
| `GET /students/{studentId}/statuses/next` | CuratorOnly |
| `GET /students/{studentId}/statuses/history` | CuratorOnly      |
| `POST /students/{studentId}/addresses` | CuratorOnly      |
| `GET /students/{studentId}/addresses` | CuratorOnly      |
| `POST /curators/me` | CuratorOnly      |
| `GET /curators/me` | CuratorOnly      |
| `PUT /curators/me` | CuratorOnly      |
| `GET /curators` | CuratorOnly      |
| `POST /addresses/me` | StudentOnly      |
| `GET /addresses/me` | StudentOnly      |
| `PUT /addresses/me/{id}` | StudentOnly      |
| `GET /addresses` | CuratorOnly      |
| `GET /addresses/{id}` | CuratorOnly |
| `PUT /addresses/{id}` | CuratorOnly |
| `POST /documents/me` | StudentOnly      |
| `GET /documents` | CuratorOnly      |
| `PATCH /documents/{documentId}/states` | CuratorOnly      |
| `GET /documents/{documentId}/states/next` | CuratorOnly      |
| `GET /documents/{documentId}/states/history` | CuratorOnly |
| `POST /documents/types` | CuratorOnly      |
| `GET /documents/types` | CuratorOrStudent |
| `GET /documents/types/{typeId}` | CuratorOrStudent |
| `PUT /documents/types/{typeId}` | CuratorOnly |
| `POST /invitations` | -                |
| `GET /invitations` | -                |
| `PATCH /invitations/{id}/states` | -                |
