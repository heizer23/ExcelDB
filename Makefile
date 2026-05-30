COMPOSE = docker compose -f deployment/docker-compose.yml \
  --env-file config.env \
  --env-file secrets.env

.PHONY: up down logs ps

up:
	$(COMPOSE) up --build -d

down:
	$(COMPOSE) down

logs:
	$(COMPOSE) logs -f

ps:
	$(COMPOSE) ps
