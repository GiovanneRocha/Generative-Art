# Impressor (C# / .NET 8) — Generative Art que *impressiona*

**Ideia:** um micro-ecossistema em C# que gera artes generativas de alta qualidade com **Flow Fields**, **Reaction–Diffusion (Gray–Scott)**, **paletas registradas via *Source Generator*** e entrega via **API Minimal** e **CLI** — com opção de **NativeAOT** para binários absurdamente rápidos.

## Como rodar
```bash
dotnet build
# API
dotnet run --project src/Impressor.Api
# Abra: http://localhost:5000/art/flow?w=1600&h=900&steps=12000&scale=0.006&seed=7&palette=VillaresBlue
# OU Reaction-Diffusion: http://localhost:5000/art/rd?w=900&h=900&it=3000&f=0.058&k=0.062&palette=Inferno

# CLI (gera PNGs)
dotnet run --project src/Impressor.Cli -- flow 1600 900 12000 0.006 7 VillaresBlue
```

### Paletas disponíveis
```
GET http://localhost:5000/palettes
```
Você pode criar sua própria paleta implementando `IPalette` e anotando a classe com `[Palette("Nome")]`. O **source generator** cria automaticamente o `PaletteRegistry` com *lookup* rápido — sem *reflection*.

## Por que isso é diferente e impressiona?
- ⚡ **Alto desempenho**: ImageSharp + loops *cache-friendly*; pronto para **NativeAOT** na CLI.
- 🧠 **Source Generator**: registro de paletas em *compile time* (zero reflexão), gerando `PaletteRegistry.g.cs`.
- 🌀 **Flow Field** estiloso**:** linhas guiadas por **ruído Perlin** criando texturas orgânicas.
- 🧪 **Reaction–Diffusion (Gray–Scott)**: padrões biológicos emergentes totalmente parametrizáveis.
- 🧰 **API Minimal** e **CLI**: plugue no seu *pipeline* criativo, automação ou render remota.

## Estrutura
```
src/
  Impressor.Core       # Arte, paletas, utilitário de imagem
  Impressor.Api        # Minimal API (image/png)
  Impressor.Cli        # CLI (NativeAOT)
  Impressor.SourceGen  # Roslyn Source Generator (PaletteRegistry)
```

## Publicação AOT (CLI)
```bash
dotnet publish src/Impressor.Cli -c Release -r win-x64 -p:PublishSingleFile=true --self-contained true
# ou linux-x64 / osx-arm64
```

**Dica:** Combine *seeds* diferentes, dimensões grandes (ex.: 4K) e *blends* de paletas para resultados ainda mais insanos. 😉
