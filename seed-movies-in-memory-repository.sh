#!/usr/bin/env bash
# Seed the Movie Archive 2.0 development API using an Admin JWT.
# Usage: ./scripts/seed-movies.sh
# Optional: set API_URL and export ADMIN_TOKEN before running.
# IDs are reserved for seed data. Existing IDs are skipped, never overwritten.
set -euo pipefail

API_URL="${API_URL:-http://localhost:8080}"
API_URL="${API_URL%/}"

if ! command -v curl >/dev/null 2>&1; then
    echo "Error: curl is required." >&2
    exit 1
fi

if [[ -z "${ADMIN_TOKEN:-}" ]]; then
    read -rs -p "Admin JWT: " ADMIN_TOKEN </dev/tty
    printf '\n'
fi

if [[ -z "$ADMIN_TOKEN" ]]; then
    echo "Error: an Admin JWT is required." >&2
    exit 1
fi

response_file="$(mktemp)"
trap 'rm -f "$response_file"' EXIT

created=0
skipped=0

seed_movie() {
    local payload="$1"
    local status

    if ! status="$(curl --silent --show-error \
        --connect-timeout 5 --max-time 20 \
        --output "$response_file" --write-out '%{http_code}' \
        --request POST \
        --header 'Content-Type: application/json' \
        --header @- \
        --data-binary "$payload" \
        "$API_URL/api/v1/movies" <<< "Authorization: Bearer $ADMIN_TOKEN")"; then
        echo "Error: could not reach the API at $API_URL." >&2
        return 1
    fi

    case "$status" in
        201)
            printf '[CREATED] %s\n' "$payload"
            created=$((created + 1))
            ;;
        409)
            printf '[SKIPPED - ID conflict] %s\n' "$payload"
            skipped=$((skipped + 1))
            ;;
        401|403)
            printf 'Error: HTTP %s. Check the Admin JWT and its expiration.\n' "$status" >&2
            return 1
            ;;
        *)
            printf 'Error: HTTP %s for %s\n' "$status" "$payload" >&2
            cat "$response_file" >&2
            printf '\n' >&2
            return 1
            ;;
    esac
}

# Terminator (theatrical feature films)
seed_movie '{"id":1001,"title":"The Terminator","year":1984}'
seed_movie '{"id":1002,"title":"Terminator 2: Judgment Day","year":1991}'
seed_movie '{"id":1003,"title":"Terminator 3: Rise of the Machines","year":2003}'
seed_movie '{"id":1004,"title":"Terminator Salvation","year":2009}'
seed_movie '{"id":1005,"title":"Terminator Genisys","year":2015}'
seed_movie '{"id":1006,"title":"Terminator: Dark Fate","year":2019}'

# RoboCop (original trilogy and theatrical remake)
seed_movie '{"id":2001,"title":"RoboCop","year":1987}'
seed_movie '{"id":2002,"title":"RoboCop 2","year":1990}'
seed_movie '{"id":2003,"title":"RoboCop 3","year":1993}'
seed_movie '{"id":2004,"title":"RoboCop","year":2014}'

# Stanley Kubrick (directed feature films)
seed_movie '{"id":3006,"title":"Lolita","year":1962}'
seed_movie '{"id":3007,"title":"Dr. Strangelove or: How I Learned to Stop Worrying and Love the Bomb","year":1964}'
seed_movie '{"id":3008,"title":"2001: A Space Odyssey","year":1968}'
seed_movie '{"id":3009,"title":"A Clockwork Orange","year":1971}'
seed_movie '{"id":3010,"title":"Barry Lyndon","year":1975}'
seed_movie '{"id":3011,"title":"The Shining","year":1980}'
seed_movie '{"id":3012,"title":"Full Metal Jacket","year":1987}'
seed_movie '{"id":3013,"title":"Eyes Wide Shut","year":1999}'

# Quentin Tarantino (solo-directed feature films; Kill Bill volumes separately)
seed_movie '{"id":4001,"title":"Reservoir Dogs","year":1992}'
seed_movie '{"id":4002,"title":"Pulp Fiction","year":1994}'
seed_movie '{"id":4003,"title":"Jackie Brown","year":1997}'
seed_movie '{"id":4004,"title":"Kill Bill: Volume 1","year":2003}'
seed_movie '{"id":4005,"title":"Kill Bill: Volume 2","year":2004}'
seed_movie '{"id":4006,"title":"Death Proof","year":2007}'
seed_movie '{"id":4007,"title":"Inglourious Basterds","year":2009}'
seed_movie '{"id":4008,"title":"Django Unchained","year":2012}'
seed_movie '{"id":4009,"title":"The Hateful Eight","year":2015}'
seed_movie '{"id":4010,"title":"Once Upon a Time... in Hollywood","year":2019}'

# James Cameron (directed narrative feature films)
seed_movie '{"id":5002,"title":"Aliens","year":1986}'
seed_movie '{"id":5003,"title":"The Abyss","year":1989}'
seed_movie '{"id":5004,"title":"True Lies","year":1994}'
seed_movie '{"id":5005,"title":"Titanic","year":1997}'
seed_movie '{"id":5006,"title":"Avatar","year":2009}'
seed_movie '{"id":5007,"title":"Avatar: The Way of Water","year":2022}'
seed_movie '{"id":5008,"title":"Avatar: Fire and Ash","year":2025}'

printf '\nSeed completed: %d created, %d skipped (ID conflict).\n' "$created" "$skipped"

