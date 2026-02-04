classDiagram
direction BT
class Categories {
nvarchar(max) Name
int CategoryId
}
class Group2Categories {
int GroupId
int CategoryId
}
class Groups {
nvarchar(max) Name
nvarchar(max) Description
datetime DateCreated
bit IsPublic
int UserId
int GroupId
}
class LinkItems {
nvarchar(max) Name
nvarchar(max) Description
nvarchar(max) SourceLink
datetime LastUpdated
int GroupId
datetime DateCreated
int LinkItemId
}
class Settings {
nvarchar(max) FromEmail
int UserId
int SettingsId
}
class Users {
nvarchar(max) FullName
nvarchar(max) Email
nvarchar(max) Phrase
datetime DateCreated
int UserId
}

Group2Categories  -->  Categories : CategoryId
Group2Categories  -->  Groups : GroupId
LinkItems  -->  Groups : GroupId
Settings  -->  Users : UserId
