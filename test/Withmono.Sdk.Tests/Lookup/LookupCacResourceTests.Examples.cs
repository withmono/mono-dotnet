// Documented example responses, copied verbatim from the Mono API reference (https://docs.mono.co/api).
namespace Withmono.Sdk.Tests.Lookup
{
    public partial class LookupCacResourceTests
    {
        // https://docs.mono.co/api/cac/business - example response 200
        private const string LookupABusinessJson = """
            {
                "status": "successful",
                "message": "CAC lookup successful",
                "timestamp": "2024-02-15T10:23:18.940Z",
                "data": [
                      {
                        "nature_of_business_name": null,
                        "classification_id": 1,
                        "delisting_status": null,
                        "company_type_name": null,
                        "active": true,
                        "id": 1234567,
                        "classification": null,
                        "business_commencement_date": "2020-10-12T23:00:00.000+00:00",
                        "approved_name": "ABC CONCEPT",
                        "branch_address": "ABC SALOON",
                        "registration_approved": true,
                        "head_office_address": null,
                        "objectives": null,
                        "registration_date": "2021-02-08T02:19:11.002+00:00",
                        "email": "abc@gmail.com",
                        "address": "ABC SALOON",
                        "city": "JALINGO",
                        "lga": "Jalingo",
                        "rc_number": "7654321",
                        "state": "TARABA"
                    },
                ]
            }
            """;

        // https://docs.mono.co/api/cac/business - example response 404 "Business not found"
        private const string BusinessNotFoundJson = """
            {
                "status": "failed",
                "message": "We couldn't find any matching records based on the information you provided. Please double-check the parameters you passed and try again",
                "timestamp": "2024-02-15T14:34:17.883Z",
                "data": null
            }
            """;

        // https://docs.mono.co/api/cac/directors - example response 200
        private const string LookupTheDirectorsJson = """
            {
                "status": "successful",
                "message": "CAC lookup successful",
                "timestamp": "2024-02-14T13:42:07.629Z",
                "data": [
                    {
                        "id": 6706910,
                        "surname": "SAMUEL",
                        "firstname": "OLAMIDE",
                        "other_name": "NOMO",
                        "email": "",
                        "business_email": "samuel@neem.com",
                        "phone_number": null,
                        "gender": "MALE",
                        "former_nationality": "",
                        "age": 56,
                        "city": "",
                        "occupation": "",
                        "former_name": "",
                        "corporation_name": "",
                        "rc_number": "",
                        "corporation_company": null,
                        "state": "LAGOS",
                        "pobox": null,
                        "accreditationnumber": "",
                        "is_lawyer": null,
                        "last_visit": 0,
                        "form_type": "International Passport",
                        "is_presenter": null,
                        "is_chairman": null,
                        "num_shares_alloted": 1,
                        "type_of_shares": "ORDINARY",
                        "date_of_birth": "1995-05-05T23:00:00.000+00:00",
                        "status": "ACTIVE",
                        "date_of_termination": null,
                        "date_of_appointment": null,
                        "date_of_change_of_address": null,
                        "former_address": null,
                        "former_postal": null,
                        "former_surname": "",
                        "former_first_name": "",
                        "former_other_name": "",
                        "date_of_status_change": null,
                        "identity_number": "A0345456618",
                        "identity_issue_state": null,
                        "other_directorship_details": "",
                        "portal_user_fk": null,
                        "affiliates_fk": null,
                        "process_type_fk": {
                            "id": 6564,
                            "name": "COMPANY_REGISTRATION",
                            "description": "Company Registration",
                            "amount": 1,
                            "type": null,
                            "product_id": "511111119",
                            "bank_code": "25670"
                        },
                        "company": null,
                        "same_person_as_fk": null,
                        "nature_of_app_or_discharge": null,
                        "is_designated": null,
                        "end_of_appointment": null,
                        "appointed_by": null,
                        "date_of_deed_of_discharge": null,
                        "date_of_resolution": null,
                        "country_fk": {
                            "id": 1,
                            "name": "NIGERIA",
                            "code": "NIGERIA"
                        },
                        "country_of_residence": null,
                        "is_carried_over_from_name_avai": null,
                        "lga": null,
                        "corporation_registration_date": null,
                        "is_company_deleted": null,
                        "government_organisation_name": null,
                        "foreign_organisation_name": null,
                        "company_street_address": null,
                        "company_state": null,
                        "company_city": null,
                        "is_corporate": null,
                        "county_of_incorporation_fk": null,
                        "nationality": null,
                        "address": "40, BUHARI CRESCENT GRA",
                        "business_address": "25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA",
                        "postcode": "",
                        "street_number": "",
                        "affiliates_residential_address": null,
                        "affiliates_psc_information": 67364910,
                        "legal_owners_of_interests": [],
                        "legal_owners_of_voting_rights": [],
                        "stock_exchange_soes": [],
                        "approved_for_notice_of_psc": null,
                        "company_address2": "",
                        "full_address2": "39, KOLA AMODU CRESCENT MAGODA GRA, LAGOS",
                        "affiliate_type_fk": {
                            "id": 7516,
                            "name": "SHAREHOLDER",
                            "description": "SHAREHOLDER"
                        }
                    }
                ]

            }
            """;

        // https://docs.mono.co/api/cac/profile - example response 200
        private const string LookupCompanyProfileJson = """
            {
                "status": "successful",
                "message": "CAC lookup successful",
                "timestamp": "2025-09-18T08:49:00.542Z",
                "data": {
                    "approved_name": "ELITE SYNERGY VENTURES",
                    "nature_of_business_name": null,
                    "registration_date": "2021-10-26T07:13:37.772Z",
                    "rc_number": "3333333",
                    "id": 7648693,
                    "classification": "BUSINESS_NAME",
                    "classification_id": 1,
                    "active": true,
                    "registration_approved": null,
                    "delisting_status": null,
                    "company_type_name": null,
                    "branch_address": "17 WUSE 2, ABUJA",
                    "business_commencement_date": "2018-03-08T00:00:00.000Z",
                    "head_office_address": null,
                    "objectives": "To DEVELOP DATA SOLUTIONS",
                    "city": null,
                    "lga": null,
                    "email": "samuel@neem.com",
                    "address": "25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA",
                    "state": null,
                    "business_email": "samuel@neem.com",
                    "business_address": "25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA",
                    "tax_id": "0010001111001",
                    "directors": [
                        {
                            "id": null,
                            "surname": "ADEKUNLE",
                            "firstname": "MUSA",
                            "other_name": "EBUKA",
                            "email": "samuel@neem.com",
                            "phone_number": "01234567899",
                            "gender": "MALE",
                            "former_name": null,
                            "city": null,
                            "occupation": null,
                            "rc_number": "3333333",
                            "state": null,
                            "lga": null,
                            "form_type": null,
                            "identity_number": null,
                            "num_shares_alloted": null,
                            "type_of_shares": null,
                            "date_of_birth": "1985-05-15T00:00:00.000Z",
                            "status": "ACTIVE",
                            "date_of_appointment": "2021-10-26T00:00:00.000Z",
                            "nationality": "NIGERIA",
                            "address": "25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA",
                            "postcode": null,
                            "street_number": null,
                            "affiliates_residential_address": "25, ADEMOLA AJAIYE CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA",
                            "affiliates_psc_information": null,
                            "affiliate_type_fk": "DIRECTOR",
                            "country_fk": null,
                            "is_chairman": null
                        }
                    ],
                    "shareholders": [
                        {
                            "id": null,
                            "surname": "ADEKUNLE",
                            "firstname": "MUSA",
                            "other_name": "EBUKA",
                            "email": "samuel@neem.com",
                            "phone_number": "01234567890",
                            "gender": "MALE",
                            "former_name": null,
                            "city": null,
                            "occupation": null,
                            "rc_number": "3333333",
                            "state": null,
                            "lga": null,
                            "form_type": null,
                            "identity_number": null,
                            "num_shares_alloted": null,
                            "type_of_shares": null,
                            "date_of_birth": "1985-05-15T00:00:00.000Z",
                            "status": "ACTIVE",
                            "date_of_appointment": null,
                            "nationality": "NIGERIA",
                            "address": "25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA",
                            "postcode": null,
                            "street_number": null,
                            "affiliates_residential_address": "25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA",
                            "affiliates_psc_information": null,
                            "affiliate_type_fk": "SHAREHOLDER",
                            "country_fk": null,
                            "is_chairman": null
                        }
                    ]
                }
            }
            """;

        // https://docs.mono.co/api/cac/profile - example response 404
        private const string ProfileNotFoundJson = """
            {
                "status": "failed",
                "message": "We couldn't find any matching records based on the information you provided. Please double-check the parameters you passed and try again",
                "timestamp": "2024-02-15T14:34:17.883Z",
            }
            """;

        // https://docs.mono.co/api/cac/psc - example response 200
        private const string LookupPersonsWithSignificantControlJson = """
            {
                "status": "successful",
                "message": "CAC lookup successful",
                "timestamp": "2025-08-29T12:34:56.789Z",
                "data": [
                    {
                        "id": 58392011,
                        "surname": "OLAMIDE",
                        "firstname": "CHIBUZOR",
                        "other_name": "CIROMA",
                        "email": "chibuzor.olamide@example.com",
                        "phone_number": null,
                        "business_email": "samuel@neem.com",
                        "gender": "MALE",
                        "former_name": null,
                        "city": "VICTORIA ISLAND",
                        "occupation": "Investor",
                        "corporation_name": null,
                        "rc_number": null,
                        "state": "LAGOS",
                        "lga": "Eti-Osa",
                        "form_type": "National ID",
                        "identity_number": "NIN123456789",
                        "num_shares_alloted": 250000,
                        "type_of_shares": "PREFERENCE",
                        "date_of_birth": "1988-11-02T00:00:00.000+00:00",
                        "status": "ACTIVE",
                        "date_of_appointment": "2023-07-15T09:20:30.000+00:00",
                        "nationality": "NIGERIA",
                        "address": "24 Adeola Odeku Street, Victoria Island, Lagos",
                        "business_address": "25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA",
                        "postcode": "101241",
                        "street_number": "24",
                        "affiliates_residential_address": "24 Adeola Odeku Street, Victoria Island, Lagos",
                        "affiliates_psc_information": 91234,
                        "affiliate_type_fk": {
                            "id": 7543,
                            "name": "PSC",
                            "description": "PERSONS WITH SIGNIFICANT CONTROL"
                        },
                        "country_fk": {
                            "id": 1,
                            "name": "NIGERIA",
                            "code": "NGA"
                        },
                        "is_chairman": false
                    },
                    {
                        "id": 72419003,
                        "surname": "PATEL",
                        "firstname": "RITA",
                        "other_name": "K.",
                        "email": "rita.patel@example.in",
                        "phone_number": null,
                        "business_email": "samuel@neem.com",
                        "gender": "FEMALE",
                        "former_name": null,
                        "city": "Mumbai",
                        "occupation": "Director",
                        "corporation_name": null,
                        "rc_number": "",
                        "state": "MAHARASHTRA",
                        "lga": null,
                        "form_type": "Passport",
                        "identity_number": "P12345678",
                        "num_shares_alloted": 750000,
                        "type_of_shares": "ORDINARY",
                        "date_of_birth": "1990-06-18T00:00:00.000+00:00",
                        "status": "ACTIVE",
                        "date_of_appointment": "2022-04-01T12:00:00.000+00:00",
                        "nationality": "INDIA",
                        "address": "Flat 12B, Palm Grove, Mumbai",
                        "business_address": "25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA",
                        "postcode": "400001",
                        "street_number": "12B",
                        "affiliates_residential_address": "Flat 12B, Palm Grove, Mumbai",
                        "affiliates_psc_information": 99321,
                        "affiliate_type_fk": {
                            "id": 7543,
                            "name": "PSC",
                            "description": "PERSONS WITH SIGNIFICANT CONTROL"
                        },
                        "country_fk": {
                            "id": 102,
                            "name": "INDIA",
                            "code": "IND"
                        },
                        "is_chairman": false
                    }
                ]
            }
            """;

        // https://docs.mono.co/api/cac/secretary - example response 200
        private const string LookupASecretaryJson = """
            {
                "status": "successful",
                "message": "CAC lookup successful",
                "timestamp": "2024-02-16T07:45:34.130Z",
                "data": [
                    {
                        "id": 19667380,
                        "surname": "SAMUEL",
                        "firstname": "OLAMIDE",
                        "other_name": "NOMO",
                        "email": "NOMO@devrel.co",
                        "phone_number": "09042658500",
                        "gender": "FEMALE",
                        "former_nationality": "",
                        "age": 0,
                        "city": "LAGOS",
                        "occupation": "",
                        "former_name": "",
                        "corporation_name": "NOMO TECHNOLOGIES",
                        "rc_number": "1343485",
                        "corporation_company": null,
                        "state": "LAGOS",
                        "pobox": null,
                        "accreditationnumber": "",
                        "is_lawyer": null,
                        "last_visit": 0,
                        "form_type": "International Passport",
                        "is_presenter": null,
                        "is_chairman": false,
                        "num_shares_alloted": null,
                        "type_of_shares": "",
                        "date_of_birth": null,
                        "status": "ACTIVE",
                        "date_of_termination": "2021-04-21T23:00:00.000+00:00",
                        "date_of_appointment": "2021-04-21T23:00:00.000+00:00",
                        "date_of_change_of_address": null,
                        "former_address": null,
                        "former_postal": null,
                        "former_surname": "",
                        "former_first_name": "",
                        "former_other_name": "",
                        "date_of_status_change": null,
                        "identity_number": "C08923468",
                        "identity_issue_state": null,
                        "other_directorship_details": null,
                        "portal_user_fk": null,
                        "affiliates_fk": null,
                        "process_type_fk": {
                            "id": 6564,
                            "name": "COMPANY_REGISTRATION",
                            "description": "Company Registration",
                            "amount": 1,
                            "type": null,
                            "product_id": "5252348309",
                            "bank_code": "29230"
                        },
                        "company": null,
                        "same_person_as_fk": null,
                        "nature_of_app_or_discharge": null,
                        "is_designated": null,
                        "end_of_appointment": null,
                        "appointed_by": null,
                        "date_of_deed_of_discharge": null,
                        "date_of_resolution": null,
                        "country_fk": {
                            "id": 1,
                            "name": "NIGERIA",
                            "code": "NIGERIA"
                        },
                        "country_of_residence": null,
                        "is_carried_over_from_name_avai": null,
                        "lga": null,
                        "corporation_registration_date": null,
                        "is_company_deleted": null,
                        "government_organisation_name": null,
                        "foreign_organisation_name": null,
                        "company_street_address": null,
                        "company_state": null,
                        "company_city": null,
                        "is_corporate": null,
                        "county_of_incorporation_fk": null,
                        "nationality": "NIGERIA",
                        "address": " NUMBER 13, VICTORIA ESTATES, LEKKI ",
                        "postcode": "",
                        "street_number": "",
                        "affiliates_residential_address": 345689,
                        "affiliates_psc_information": 12347380,
                        "legal_owners_of_interests": [],
                        "legal_owners_of_voting_rights": [],
                        "stock_exchange_soes": [],
                        "approved_for_notice_of_psc": null,
                        "company_address2": "",
                        "full_address2": "NUMBER 13, VICTORIA ESTATES, LEKKI ",
                        "affiliate_type_fk": {
                            "id": 5678,
                            "name": "SECRETARY_COMPANY",
                            "description": "SECRETARY_COMPANY"
                        }
                    }
                ]
            }
            """;

        // https://docs.mono.co/api/cac/shareholder - example response 200
        private const string LookupShareholderDetailsJson = """
            {
                "status": "successful",
                "message": "CAC lookup successful",
                "timestamp": "2024-02-14T13:42:07.629Z",
                "data": [
                    {
                        "id": 6706910,
                        "surname": "SAMUEL",
                        "firstname": "OLAMIDE",
                        "other_name": "NOMO",
                        "email": "",
                        "business_email": "samuel@neem.com",
                        "phone_number": "",
                        "gender": "MALE",
                        "former_nationality": "",
                        "age": 56,
                        "city": "",
                        "occupation": "",
                        "former_name": "",
                        "corporation_name": "",
                        "rc_number": "",
                        "corporation_company": null,
                        "state": "LAGOS",
                        "pobox": null,
                        "accreditationnumber": "",
                        "is_lawyer": null,
                        "last_visit": 0,
                        "form_type": "International Passport",
                        "is_presenter": null,
                        "is_chairman": null,
                        "num_shares_alloted": 1,
                        "type_of_shares": "ORDINARY",
                        "date_of_birth": "1995-05-05T23:00:00.000+00:00",
                        "status": "ACTIVE",
                        "date_of_termination": null,
                        "date_of_appointment": null,
                        "date_of_change_of_address": null,
                        "former_address": null,
                        "former_postal": null,
                        "former_surname": "",
                        "former_first_name": "",
                        "former_other_name": "",
                        "date_of_status_change": null,
                        "identity_number": "A0345456618",
                        "identity_issue_state": null,
                        "other_directorship_details": "",
                        "portal_user_fk": null,
                        "affiliates_fk": null,
                        "process_type_fk": {
                            "id": 6564,
                            "name": "COMPANY_REGISTRATION",
                            "description": "Company Registration",
                            "amount": 1,
                            "type": null,
                            "product_id": "511111119",
                            "bank_code": "25670"
                        },
                        "company": null,
                        "same_person_as_fk": null,
                        "nature_of_app_or_discharge": null,
                        "is_designated": null,
                        "end_of_appointment": null,
                        "appointed_by": null,
                        "date_of_deed_of_discharge": null,
                        "date_of_resolution": null,
                        "country_fk": {
                            "id": 1,
                            "name": "NIGERIA",
                            "code": "NIGERIA"
                        },
                        "country_of_residence": null,
                        "is_carried_over_from_name_avai": null,
                        "lga": null,
                        "corporation_registration_date": null,
                        "is_company_deleted": null,
                        "government_organisation_name": null,
                        "foreign_organisation_name": null,
                        "company_street_address": null,
                        "company_state": null,
                        "company_city": null,
                        "is_corporate": null,
                        "county_of_incorporation_fk": null,
                        "nationality": null,
                        "address": "40, BUHARI CRESCENT GRA",
                        "business_address": "25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA",
                        "postcode": "",
                        "street_number": "",
                        "affiliates_residential_address": null,
                        "affiliates_psc_information": 67364910,
                        "legal_owners_of_interests": [],
                        "legal_owners_of_voting_rights": [],
                        "stock_exchange_soes": [],
                        "approved_for_notice_of_psc": null,
                        "company_address2": "",
                        "full_address2": "39, KOLA AMODU CRESCENT MAGODA GRA, LAGOS",
                        "affiliate_type_fk": {
                            "id": 7516,
                            "name": "SHAREHOLDER",
                            "description": "SHAREHOLDER"
                        }
                   }
                ]
              }
            """;

        // https://docs.mono.co/api/cac/status-report - example response 404
        private const string StatusReportNotFoundJson = """
            {
                "status": "failed",
                "message": "We couldn't find any matching records based on the information you provided. Please double-check the parameters you passed and try again",
                "timestamp": "2024-02-15T14:34:17.883Z"
            }
            """;
    }
}
