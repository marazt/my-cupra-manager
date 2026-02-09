CURRENT_DATETIME_SHORT := $(shell date +"%d%m%Y%H%M%S")
CURRENT_DATETIME := $(shell date +"%Y-%m-%d %H:%M:%S")
CURRNET_COMMIT := $(shell git rev-parse --short HEAD)

format:
	dotnet format whitespace
	dotnet format style

run-local:
	cp "/Users/marekpolak/Projects/private/my-cupra-manager/MyCupraManager/App/db/mcm.db" "/Users/marekpolak/Projects/private/my-cupra-manager/MyCupraManager/App/db/mcm_$(CURRENT_DATETIME_SHORT).db"
	make down-local
	docker compose --env-file .env -f docker-compose.local.yaml up -d

run-local-build:
	cp "/Users/marekpolak/Projects/private/my-cupra-manager/MyCupraManager/App/db/mcm.db" "/Users/marekpolak/Projects/private/my-cupra-manager/MyCupraManager/App/db/mcm_$(CURRENT_DATETIME_SHORT).db"
	make down-local
	docker compose --env-file .env -f docker-compose.local.yaml up -d --build-arg GIT_COMMIT="$(CURRNET_COMMIT)" --build-arg GIT_TAG="not-set" --build-arg TIMESTAMP="$(CURRENT_DATETIME)" --build

down-local:
	docker compose -f docker-compose.local.yaml down
