# archive-service

Gives the client old telemetry and recorded videos. It only reads: it never changes or deletes a recording.

- Telemetry is saved in MongoDB by `mongo-consumer`.
- Videos are recorded by Wowza, in files of 30 minutes.
- This service registers each finished video in MongoDB, with the drone and the exact start time.

## Addresses

All of them start with `/api/archive/v1`. Every time must include a time zone.

| Address | Answer |
|---|---|
| `GET /telemetry?droneId=&from=&to=` | All the packets in the range, up to 60 minutes |
| `GET /telemetry/around?droneId=&utc=` | The packet before the moment and the packet after it, up to 10 seconds away, and the usual time between two packets |
| `GET /recordings?droneId=&from=&to=` | The recordings in the range, up to 31 days |
| `GET /recordings/{fileName}/video` | The video. The player can jump to any minute |
| `GET /recordings/status` | Free disk space |
| `POST /recordings/webhook` | Wowza calls it when a recording is finished |

Example:

```
http://localhost:5200/api/archive/v1/recordings?droneId=uav-truck-01&from=2026-12-30T00:00:00Z&to=2026-12-31T00:00:00Z
```

Swagger is on http://localhost:5200.

## Exact start time

The time in the Wowza file name can be many seconds off. So every 20 seconds the service saves
the hash and the time of one live picture. When a recording is finished it looks for the same
pictures in the file, and calculates when the file really started.

`startIsExact` is `false` when it was not possible, for example when the service was off during the
recording or when the file is very short. Then the time of Wowza is used.

## Disk

When less than `MinFreeGb` is left, the service writes a critical log and stops all the recordings.
It deletes nothing. To record again, free some space and restart uav-manager.

## Settings

In `appsettings.json`, or as environment variables, for example `Recordings__Folder`.

| Setting | Meaning |
|---|---|
| `Mongo:ConnectionString`, `Mongo:Database` | The archive database |
| `Recordings:Folder` | The content folder of Wowza |
| `Recordings:MinFreeGb` | When to stop recording |
| `Wowza:BaseUrl`, `Wowza:Username`, `Wowza:Password` | Needed to stop the recordings. Never commit the password |
| `UavManager:BaseUrl` | Where the list of drones comes from |
| `LiveStream:Host` | Replaces the host in the video links. Needed in Docker, where `localhost` is the container itself |

## Run

Normally it runs in Docker, see the `devops` repository. The database needs its indexes first:

```
mongosh mongodb://localhost:27017/raven_archive mongo/create-indexes.js
```

To run it without Docker, `ffmpeg` and `ffprobe` must be installed:

```
dotnet run
```
