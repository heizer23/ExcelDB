import psycopg2
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel

from .db import get_conn, put_conn

app = FastAPI(title="ExcelDB API")


class KeyFigureCreate(BaseModel):
    name: str


@app.get("/health")
def health():
    return {"status": "ok"}


@app.get("/api/key-figures")
def list_key_figures():
    conn = get_conn()
    try:
        with conn.cursor() as cur:
            cur.execute("SELECT id, name, created_at FROM key_figures ORDER BY created_at")
            rows = cur.fetchall()
            return [{"id": str(r[0]), "name": r[1], "created_at": r[2].isoformat()} for r in rows]
    finally:
        put_conn(conn)


@app.post("/api/key-figures", status_code=201)
def create_key_figure(payload: KeyFigureCreate):
    conn = get_conn()
    try:
        with conn.cursor() as cur:
            cur.execute(
                "INSERT INTO key_figures (name) VALUES (%s) RETURNING id, name, created_at",
                (payload.name,),
            )
            row = cur.fetchone()
            conn.commit()
            return {"id": str(row[0]), "name": row[1], "created_at": row[2].isoformat()}
    except psycopg2.errors.UniqueViolation:
        conn.rollback()
        raise HTTPException(status_code=409, detail="Key figure already exists")
    finally:
        put_conn(conn)
