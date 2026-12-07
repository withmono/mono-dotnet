// Documented example responses, copied verbatim from the Mono API reference (https://docs.mono.co/api).
namespace Withmono.Sdk.Tests.Lookup
{
    public partial class LookupWatchlistResourceTests
    {
        // https://docs.mono.co/api/watchlist/batch-screening - example response 200
        private const string BatchScreeningJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2026-03-24T21:35:22.029Z",
              "data": [
                "aml_scr_b0226912fed52e6ac9e588ef98bf9231",
                "aml_scr_2f4e0181f655adc9353802e5e0d26b3e"
              ]
            }
            """;

        // https://docs.mono.co/api/watchlist/batch-screening - example response 400 "Validation Error"
        private const string BatchScreeningValidationErrorJson = """
            {
              "status": "error",
              "message": "Invalid payload",
              "trace_id": "e50561e1-4478-49ac-ac75-564a90fca818",
              "timestamp": "2026-03-24T21:32:35.372Z",
              "errors": [
                {
                  "field": "entries",
                  "message": "entries must contain no more than 1000 elements, entries must contain at least 1 elements, entries must be an array"
                }
              ]
            }
            """;

        // https://docs.mono.co/api/watchlist/get-audit-log - example response 200 "Success"
        private const string GetAuditLogJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2026-03-24T10:45:11.184Z",
              "data": {
                "events": [
                  {
                    "event": "mono.events.watchlist.screening_created",
                    "timestamp": "2026-03-24T10:44:58.073Z",
                    "data": {
                      "title": "Screening created",
                      "description": "User created a screening"
                    }
                  },
                  {
                    "event": "mono.events.watchlist.match_found",
                    "timestamp": "2026-03-24T10:44:58.156Z",
                    "data": {
                      "title": "Match found",
                      "description": "Screening attempt found a match"
                    }
                  }
                ]
              }
            }
            """;

        // https://docs.mono.co/api/watchlist/get-screening-result - example response 200 "Processing"
        private const string GetScreeningResultProcessingJson = """
            {
              "status": "successful",
              "message": "Watchlist screening is still processing, please try again later",
              "timestamp": "2026-03-24T10:45:14.631Z",
              "data": {
                "id": "aml_scr_c957dbe8cc42a663abfadc085d2a8f08",
                "status": "processing",
                "message": "Watchlist screening is still processing, please try again later"
              }
            }
            """;

        // https://docs.mono.co/api/watchlist/get-screening-result - example response 200 "Completed"
        private const string GetScreeningResultCompletedJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2026-05-07T10:45:09.969Z",
              "data": {
                "id": "aml_scr_3f3a3683dec3b895914ad2b6c953a002",
                "status": "completed",
                "type": "individual",
                "match_found": true,
                "match_score": 97,
                "risk_level": "medium",
                "risk_reason": "Match found on Wikidata PEP and ANN PEP Positions with exact match on name and date of birth",
                "risk_breakdown": {
                  "high": [],
                  "medium": ["wd_peps", "ann_pep_positions"],
                  "low": []
                },
                "report_url": "https://api.withmono.com/v2/lookup/watchlist/aml_scr_3f3a3683dec3b895914ad2b6c953a002/report",
                "matched_fields": [
                  {
                    "input_field": "name",
                    "input_value": "Amina Kolade",
                    "matched_value": "Amina Kolade",
                    "confidence_score": 100
                  },
                  {
                    "input_field": "date_of_birth",
                    "input_value": "1941-08-17",
                    "matched_value": "1941-08-17",
                    "confidence_score": 100
                  }
                ]
              }
            }
            """;

        // https://docs.mono.co/api/watchlist/get-screening-result - example response 200 "Completed - Detailed Individual Result"
        private const string GetScreeningResultDetailedIndividualJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2026-05-07T10:45:09.969Z",
              "data": {
                "id": "aml_scr_3f3a3683dec3b895914ad2b6c953a002",
                "status": "completed",
                "type": "individual",
                "match_found": true,
                "match_score": 97,
                "risk_level": "medium",
                "risk_reason": "Match found on Wikidata PEP and ANN PEP Positions with exact match on name and date of birth",
                "risk_breakdown": {
                  "high": [],
                  "medium": ["wd_peps", "ann_pep_positions"],
                  "low": []
                },
                "report_url": "https://api.withmono.com/v2/lookup/watchlist/aml_scr_3f3a3683dec3b895914ad2b6c953a002/report",
                "matched_fields": [
                  {
                    "input_field": "name",
                    "input_value": "Amina Kolade",
                    "matched_value": "Amina Kolade",
                    "confidence_score": 100
                  },
                  {
                    "input_field": "gender",
                    "input_value": "male",
                    "matched_value": "male",
                    "confidence_score": 100
                  },
                  {
                    "input_field": "country",
                    "input_value": "NG",
                    "matched_value": "NG",
                    "confidence_score": 100
                  },
                  {
                    "input_field": "bvn",
                    "input_value": "22300000000",
                    "matched_value": "22300000000",
                    "confidence_score": 100
                  }
                ],
                "result": {
                  "subject": {
                    "name": "Amina Kolade",
                    "aliases": [
                      "Test Alias",
                      "Another Name"
                    ],
                    "date_of_birth": "1980-01-15",
                    "gender": "female",
                    "citizenship": [
                      "NG",
                      "ng"
                    ],
                    "birth_place": "Lagos, Nigeria",
                    "classification": "pep",
                    "topics": [
                      "role.pep",
                      "sanction"
                    ],
                    "notes": "This is a mock screening result for testing purposes"
                  },
                  "positions": [
                    {
                      "title": "Minister of Finance",
                      "start_date": "2020",
                      "end_date": "2024",
                      "status": "ended"
                    },
                    {
                      "title": "Senator",
                      "start_date": "2015",
                      "end_date": "2020",
                      "status": "ended"
                    }
                  ],
                  "education": [
                    "University of Lagos"
                  ],
                  "source": {
                    "datasets": [
                      "wd_peps",
                      "ann_pep_positions",
                      "pep_database",
                      "NIBSS"
                    ],
                    "confidence_score": 97,
                    "matched_on": [
                      "name",
                      "gender",
                      "country",
                      "bvn"
                    ],
                    "first_seen": "2020-01-01T00:00:00Z",
                    "last_seen": "2024-01-01T00:00:00Z"
                  }
                }
              }
            }
            """;

        // https://docs.mono.co/api/watchlist/get-screening-result - example response 200 "Completed - Detailed Entity Result"
        private const string GetScreeningResultDetailedEntityJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2026-05-07T10:45:12.341Z",
              "data": {
                "id": "aml_scr_3f1210b7979cee4529961d50c1abff1c",
                "status": "completed",
                "type": "entity",
                "match_found": true,
                "match_score": 100,
                "risk_level": "high",
                "risk_reason": "Match found on OFAC SDN with exact match on name",
                "risk_breakdown": {
                  "high": ["ofac_sdn"],
                  "medium": [],
                  "low": []
                },
                "report_url": "https://api.withmono.com/v2/lookup/watchlist/aml_scr_3f1210b7979cee4529961d50c1abff1c/report",
                "matched_fields": [
                  {
                    "input_field": "name",
                    "input_value": "Rosneft",
                    "matched_value": "Rosneft",
                    "confidence_score": 100
                  }
                ],
                "result": {
                  "entity": {
                    "name": "Rosneft",
                    "aliases": [
                      "Mock Corp",
                      "MC Ltd"
                    ],
                    "unique_entity_ids": [
                      "MOCK-ENT-001"
                    ],
                    "country": "NG",
                    "address": "123 Test Street, Lagos, Nigeria",
                    "incorporation_date": "2010-05-20",
                    "topics": [
                      "sanction",
                      "debarred"
                    ],
                    "classification": "LegalEntity"
                  },
                  "source": {
                    "datasets": [
                      "ofac_sdn",
                      "un_sanctions"
                    ],
                    "confidence_score": 100,
                    "matched_on": [
                      "name"
                    ],
                    "first_seen": "2018-06-15T00:00:00Z",
                    "last_seen": "2024-01-01T00:00:00Z"
                  }
                }
              }
            }
            """;

        // https://docs.mono.co/api/watchlist/start-monitoring - example response 200 "Success"
        private const string StartMonitoringJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2026-03-24T10:45:02.273Z",
              "data": {
                "id": "aml_scr_c957dbe8cc42a663abfadc085d2a8f08",
                "status": "successful"
              }
            }
            """;

        // https://docs.mono.co/api/watchlist/stop-monitoring - example response 200 "Success"
        private const string StopMonitoringJson = """
            {
              "status": "successful",
              "message": "Watchlist monitoring job stopped successfully",
              "timestamp": "2026-03-24T10:45:17.208Z",
              "data": {
                "id": "aml_scr_c957dbe8cc42a663abfadc085d2a8f08",
                "status": "success",
                "message": "Watchlist monitoring job stopped successfully"
              }
            }
            """;

        // https://docs.mono.co/api/watchlist/submit-screening - example response 200 "Success"
        private const string SubmitScreeningJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2026-03-24T10:43:39.831Z",
              "data": {
                "id": "aml_scr_16934a4a4ea2bba9a7855b7f3f74714b",
                "status": "processing"
              }
            }
            """;
    }
}
