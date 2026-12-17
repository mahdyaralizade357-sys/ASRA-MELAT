# Third-party notices

## Victoria-Like
Repository: https://github.com/Minevra-co/victoria-like  
License: MIT  
Copyright: Copyright (c) 2026 Gideon Potok

Files reviewed as implementation references:
- `server/src/VictoriaLike.Core/Domain/Entities.cs`
- `server/src/VictoriaLike.Core/Domain/ValueObjects.cs`
- `server/src/VictoriaLike.Core/Simulation/Systems/PopNeedsStage.cs`
- `server/src/VictoriaLike.Core/Simulation/Systems/EmploymentAssignmentStage.cs`
- `server/src/VictoriaLike.Core/Simulation/Systems/FactoryProductionStage.cs`
- `server/src/VictoriaLike.Core/Simulation/Systems/MarketPricingStage.cs`
- `server/content/goods.json`

The Asra Mellat simulation pipeline has been independently adapted to its own domain model and is not a verbatim copy of these source files. The upstream project is distributed under the MIT License; its copyright and permission notice are reproduced below for attribution.

MIT License

Copyright (c) 2026 Gideon Potok

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.


## World country boundaries
- Repository: https://github.com/BenPortner/geojson-atlas
- Dataset: Natural Earth 1:50m world country boundaries (GeoJSON)
- License: CC0 1.0 Universal (public domain)
- Source file: https://github.com/BenPortner/geojson-atlas/blob/main/geojson/natural_earth/world/50m/ne_50m_admin_0_countries.geojson
- The GeoJSON dataset is included locally at `assets/world-countries-50m.geojson`. Map rendering uses Leaflet 1.9.4 and CARTO dark basemap tiles; Leaflet is BSD-2-Clause and CARTO basemap attribution is shown in-map.
