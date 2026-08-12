# EliteDangerousRegionMap provenance

Originating project:
EliteDangerousRegionMap

Repository:
https://github.com/klightspeed/EliteDangerousRegionMap

Pinned upstream commit:
6c1191a58e1e593966f44f16235ab39d1ad24d84

Extraction time:
2026-08-12T00:34:29Z

Applicable upstream license:
MIT

Directly reused artifact:
RegionMapData.cs

Upstream RegionMapData.cs SHA-256 before ARGUS nullability annotation:
47f21091a2010f9cfa26aa739bb9b54dcda32ebd84c616abe9fafb76c8e52d69

LICENSE SHA-256:
f53e7fcde70b59ecfda402dac7bc35700c56f1472eec46bd26acc9bad06676b6

ARGUS adaptation:
- RegionMapData.cs retains the upstream generated Codex-region values. ARGUS changes only the RegionNames declaration from string[] to string?[] because upstream intentionally stores null at index 0 and ARGUS enables nullable reference-type analysis.
- RegionMapCore.cs is an ARGUS-owned minimal deterministic consumer.
- ARGUS uses only SystemAddress/id64 to boxel to Codex-region resolution.
- Upstream EDSM lookup, networking, CLI behaviour and unrelated application code are not included.
- Galactic region remains separate from body-local environmental facts.
- The original upstream LICENSE is redistributed beside the reused dataset.

ARGUS vendored RegionMapData.cs SHA-256 after nullability annotation:
f66982650aeafca880f5f6f28e6d83ac911f3c624908f7baace4c54e84910029
Purpose:
Provide offline deterministic galactic-region knowledge for later ARGUS
Understanding without importing foreign cognition or requiring an online
service.
