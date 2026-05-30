from pydantic_settings import BaseSettings


class Settings(BaseSettings):
    postgres_host: str = "localhost"
    postgres_port: int = 5432
    postgres_db: str = "exceldb"
    postgres_user: str = "exceldb"
    postgres_password: str = "exceldb"


settings = Settings()
