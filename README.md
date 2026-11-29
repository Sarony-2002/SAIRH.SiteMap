# SAIRH.SiteMap

An interactive exhibition floor plan and NFC booth check-in module built with ASP.NET Core (.NET 10) for the Saudi Summit on AI in Radiology and Health Innovation (SAIRH).

## Overview

`SAIRH.SiteMap` tracks live booth occupancy and attendee check-ins across the exhibition halls using physical NTAG213 NFC tags. When an attendee taps an NFC tag at a booth, the browser triggers a `GET` request to the Web API, registering the visit and activating a 5-minute busy cooldown timer for that booth on the live site map.

### Key Features

* **Hall Coverage:** Supports booth status tracking for the Research Screen Hall (`R1`–`R30`) and the Sponsor Hall (`S1`–`S15`).
* **NFC Check-In Endpoint:** Processes incoming `GET` requests from physical NTAG213 tags (`GET /api/Map/scan?boothCode={code}&userId={id}`) without requiring a custom mobile app.
* **5-Minute Cooldown Logic:** Automatically marks a scanned booth as busy for 5 minutes before resetting its availability state.
* **Decoupled Architecture:** Separates domain models and business logic (`SiteMap.Core`) from the REST API host and interactive HTML5/SVG frontend (`SiteMap.ApiTester`).
