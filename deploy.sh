#!/bin/bash
# ═══════════════════════════════════════════════════════════
# Deploy Device Manager API til slottetsql-serveren
# ═══════════════════════════════════════════════════════════
# Kør fra lokal arbejdsmappe:
#   ./deploy.sh
#
# Krav:
#   - SSH-adgang til ralle@192.168.0.17 (password eller nøgle)
#   - Repo på GitHub (gzmester/Device-manager) — pull'es på serveren
#   - .env fil oprettet i /home/ralle/docker/devicemanager/.env
# ═══════════════════════════════════════════════════════════
set -e

SERVER=ralle@192.168.0.17
REMOTE_DIR=/home/ralle/docker/devicemanager
REPO_URL=https://github.com/gzmester/Device-manager.git

echo "═══ 1. Forbinder til $SERVER ═══"
ssh "$SERVER" "mkdir -p $REMOTE_DIR"

echo "═══ 2. Puller nyeste kode på serveren ═══"
ssh "$SERVER" "if [ -d $REMOTE_DIR/.git ]; then
    cd $REMOTE_DIR && git fetch origin && git reset --hard origin/main
  else
    git clone $REPO_URL $REMOTE_DIR && cd $REMOTE_DIR && git checkout main
  fi"

echo "═══ 3. Tjekker .env eksisterer (secret — oprettes manuelt) ═══"
ssh "$SERVER" "if [ ! -f $REMOTE_DIR/.env ]; then
    echo '⚠️  $REMOTE_DIR/.env mangler — kopier .env.example og udfyld:'
    echo '    cp $REMOTE_DIR/.env.example $REMOTE_DIR/.env'
    echo '    nano $REMOTE_DIR/.env'
    echo '    Sæt især: DB_SERVER=mysql, DB_USER=gruppe8, DB_PASSWORD=<rigtig>, JWT_KEY=<min 32 tegn>'
    exit 1
  else
    echo '✓ .env findes'
  fi"

echo "═══ 4. Bygger og starter API-container ═══"
ssh "$SERVER" "cd $REMOTE_DIR && docker compose -f docker-compose.prod.yml up -d --build"

echo "═══ 5. Verificér container kører ═══"
ssh "$SERVER" "docker ps --filter name=devicemanager-api --format 'table {{.Names}}\t{{.Status}}\t{{.Ports}}'"

echo ""
echo "✅ Deploy færdig — test på https://api.slottetsql.duckdns.org/health"
echo "   API-docs: https://api.slottetsql.duckdns.org/scalar/v1"