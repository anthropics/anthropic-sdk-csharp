fix(meai): send structured tool results as compact JSON

Structured results used to be indented, which added input tokens. A conversation that already has one in its history gets a single prompt cache miss after upgrading.
