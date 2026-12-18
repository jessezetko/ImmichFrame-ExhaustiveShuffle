using ImmichFrame.Core.Api;
using Newtonsoft.Json;
using NUnit.Framework;

namespace ImmichFrame.Core.Tests.Api;

[TestFixture]
public class ImmichV4DeserializationTests
{
    [Test]
    public void SearchResponseDto_DeserializesWithoutAlbumsOrFacetsOrTotal()
    {
        const string json = """
            {
              "assets": {
                "count": 1,
                "nextCursor": "cursor-123",
                "nextPage": null,
                "items": [
                  {
                    "id": "11111111-1111-4111-8111-111111111111",
                    "checksum": "abc123",
                    "createdAt": "2026-12-18T12:00:00.000Z",
                    "fileCreatedAt": "2026-12-18T12:00:00.000Z",
                    "fileModifiedAt": "2026-12-18T12:00:00.000Z",
                    "hasMetadata": true,
                    "isArchived": false,
                    "isEdited": false,
                    "isFavorite": false,
                    "isOffline": false,
                    "isTrashed": false,
                    "localDateTime": "2026-12-18T12:00:00.000Z",
                    "originalFileName": "photo.jpg",
                    "originalPath": "/upload/photo.jpg",
                    "ownerId": "22222222-2222-4222-8222-222222222222",
                    "type": "IMAGE",
                    "updatedAt": "2026-12-18T12:00:00.000Z",
                    "visibility": "timeline",
                    "duration": null,
                    "height": 1080,
                    "width": 1920,
                    "thumbhash": null,
                    "stack": null
                  }
                ]
              }
            }
            """;

        var result = JsonConvert.DeserializeObject<SearchResponseDto>(json);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Assets.Count, Is.EqualTo(1));
        Assert.That(result.Assets.NextCursor, Is.EqualTo("cursor-123"));
        Assert.That(result.Assets.Items, Has.Count.EqualTo(1));
        Assert.That(result.Assets.Items.First().Stack, Is.Null);
    }

    [Test]
    public void AssetFaceResponseDto_DeserializesNullablePerson()
    {
        const string json = """
            {
              "id": "11111111-1111-4111-8111-111111111111",
              "boundingBoxX1": 10,
              "boundingBoxX2": 100,
              "boundingBoxY1": 20,
              "boundingBoxY2": 120,
              "imageHeight": 1080,
              "imageWidth": 1920,
              "person": null
            }
            """;

        var face = JsonConvert.DeserializeObject<AssetFaceResponseDto>(json);

        Assert.That(face, Is.Not.Null);
        Assert.That(face!.Person, Is.Null);
    }

    [Test]
    public void ServerVersionResponseDto_DeserializesV4PayloadWithFeatureLevel()
    {
        const string json = """
            {
              "major": 4,
              "minor": 0,
              "patch": 0,
              "prerelease": null,
              "featureLevel": 1
            }
            """;

        var version = JsonConvert.DeserializeObject<ServerVersionResponseDto>(json);

        Assert.That(version, Is.Not.Null);
        Assert.That(version!.Major, Is.EqualTo(4));
        Assert.That(version.Minor, Is.EqualTo(0));
        Assert.That(version.Patch, Is.EqualTo(0));
        Assert.That(version.FeatureLevel, Is.EqualTo(1));
    }
}
