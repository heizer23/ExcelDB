.PHONY: up down logs ps

up:
	docker compose -f deployment/docker-compose.yml up --build -d

down:
	docker compose -f deployment/docker-compose.yml down

logs:
	docker compose -f deployment/docker-compose.yml logs -f

ps:
	docker compose -f deployment/docker-compose.yml ps
