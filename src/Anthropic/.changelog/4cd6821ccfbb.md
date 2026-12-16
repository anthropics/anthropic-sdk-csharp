fix(client): fall back to IPv4 or IPv6 when the other doesn't respond

The default `HttpClient` on .NET 8 and later now tries a host's next IP address if one hasn't connected after 250 ms, and uses whichever connects first. If you allowlist IP addresses, include both IPv4 and IPv6 ranges.
