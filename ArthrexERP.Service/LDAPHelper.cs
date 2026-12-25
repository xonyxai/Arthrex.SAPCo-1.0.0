using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace ArthrexERP.ConfirmationService
{
     /// <summary>
        /// The ad helper.
        /// </summary>
        public class LDAPHelper
        {
            private static readonly string LdapPath = Constants.LdapPath;

            /// <summary>
            /// The _default domain.
            /// </summary>
            private const string Domain = @"ARTHREX";

            /// <summary>
            /// The ad user info item.
            /// </summary>
            public enum ADUserInfoItem
            {
                /// <summary>
                /// The city.
                /// </summary>
                [Description("l")]
                City,

                /// <summary>
                /// The company.
                /// </summary>
                [Description("company")]
                Company,

                /// <summary>
                /// The country.
                /// </summary>
                [Description("cn")]
                Country,

                /// <summary>
                /// The department.
                /// </summary>
                [Description("department")]
                Department,

                /// <summary>
                /// The display name.
                /// </summary>
                [Description("displayName")]
                DisplayName,

                /// <summary>
                /// The email.
                /// </summary>
                [Description("mail")]
                Email,

                /// <summary>
                /// The employee number.
                /// </summary>
                [Description("employeeID")]
                EmployeeID,

                /// <summary>
                /// The employee number.
                /// </summary>
                [Description("employeeNumber")]
                EmployeeNumber,

                /// <summary>
                /// The first name.
                /// </summary>
                [Description("givenName")]
                FirstName,

                /// <summary>
                /// The last name.
                /// </summary>
                [Description("sn")]
                LastName,

                /// <summary>
                /// The manager.
                /// </summary>
                [Description("manager")]
                Manager,

                /// <summary>
                /// The mobile.
                /// </summary>
                [Description("mobile")]
                Mobile,

                /// <summary>
                /// The phone.
                /// </summary>
                [Description("telephoneNumber")]
                Phone,

                /// <summary>
                /// The postal code.
                /// </summary>
                [Description("postalCode")]
                PostalCode,

                /// <summary>
                /// The state.
                /// </summary>
                [Description("st")]
                State,

                /// <summary>
                /// The street address.
                /// </summary>
                [Description("streetAddress")]
                StreetAddress,

                /// <summary>
                /// The title.
                /// </summary>
                [Description("title")]
                Title,
            }


            #region Methods ..................................................................

            /// <summary>
            /// Get username without domain of active directory full username.
            /// </summary>
            /// <param name="fullUsername"></param>
            /// <returns>Returns AD User Friendly Name</returns>
            public static string GetFriendlyADUsername(string fullUsername)
            {
                string username = fullUsername;

                if (fullUsername.Contains('\\'))
                {
                    string[] parts = fullUsername.Split(new[] { '\\' });
                    username = parts[1];
                }

                return username;
            }

            /// <summary>
            /// Return Arthrex Employee Number
            /// </summary>
            /// <param name="fullUsername">
            /// The full Username.
            /// </param>
            /// <returns> Employee Number (Badge)
            /// </returns>
            public static string EmployeeNumber(string fullUsername)
            {
                string userName = GetFriendlyADUsername(fullUsername);

                string employeeNumber = string.Empty;

                // Validation
                if (string.IsNullOrEmpty(userName))
                {
                    return string.Empty;
                }

                var search = new DirectorySearcher();
                search.PropertiesToLoad.Add("cn");
                search.PropertiesToLoad.Add("employeeNumber");

                search.Filter = string.Format("(Name={0})", userName);

                SearchResult result = search.FindOne();

                if (result != null)
                {
                    // Get the user AD entry
                    var adEntry = result.GetDirectoryEntry();

                    employeeNumber = adEntry.Properties["employeeNumber"].Value.ToString();
                }

                return employeeNumber;
            }

            /// <summary>
            /// Return Arthrex Employee ID
            /// </summary>
            /// <param name="fullUsername">
            /// The full Username.
            /// </param>
            /// <returns> Employee ID Number
            /// </returns>
            public static string EmployeeID(string fullUsername)
            {
                string userName = GetFriendlyADUsername(fullUsername);



                // Validation
                if (string.IsNullOrEmpty(userName))
                {
                    return string.Empty;
                }

                var search = new DirectorySearcher();
                //search.Filter = "(&(objectCategory=Person)(objectClass=User)(employeeNumber=00003431))";
                //search.PropertiesToLoad.Add("cn");

                search.Filter = string.Format("(SAMAccountName={0})", userName);


                //string.Format("(SAMAccountName={0})", "2650");
                search.PropertiesToLoad.Add("employeeID");
                SearchResult result = search.FindOne();

                if (result != null)
                {
                }

                return string.Empty;
            }

            /// <summary>
            /// ValidateUserByBadge
            /// </summary>
            /// <param name="badgeNumber"></param>
            /// <returns></returns>
            public static string[] ValidateUserByBadge(string badgeNumber)
            {

                string[] UserInfo = null;

                var search = new DirectorySearcher
                {
                    Filter = $"(&(objectCategory=Person)(objectClass=User)(employeeNumber={badgeNumber}))"
                };
                search.PropertiesToLoad.Add("sAMAccountName");
                var result = search.FindOne();

                if (result != null)
                {
                    // Get the user AD entry
                    var adEntry = result.GetDirectoryEntry();

                    UserInfo = new[] { adEntry.Properties["samAccountName"].Value.ToString(), adEntry.Properties["name"].Value.ToString(), adEntry.Properties["employeeID"].Value.ToString() };
                }

                return UserInfo;
            }

            /// <summary>
            /// Check if a user account exists in Active Directory
            /// </summary>
            /// <param name="fullUsername"></param>
            /// <returns>True if User exists in AD</returns>
            public static bool UserExistsInAD(string fullUsername)
            {
                bool exists = false;
                string userName = GetFriendlyADUsername(fullUsername);

                // Validation
                if (string.IsNullOrEmpty(userName))
                {
                    return false;
                }

                var search = new DirectorySearcher();
                search.Filter = string.Format("(SAMAccountName={0})", userName);
                search.PropertiesToLoad.Add("cn");
                SearchResult result = search.FindOne();

                if (result != null)
                {
                    exists = true;
                }

                return exists;
            }

            /// <summary>
            /// SearchForADGroup
            /// </summary>
            /// <param name="groupName"></param>
            public static void SearchForADGroup(string groupName)
            {

                using (var ctx = new PrincipalContext(ContextType.Domain))
                {

                    var qbeGroup = new GroupPrincipal(ctx);

                    qbeGroup.Name = $"{groupName}*";

                    var srch = new PrincipalSearcher(qbeGroup);

                    var groupsFound = srch.FindAll();

                    foreach (var found in groupsFound)
                    {
                        // do whatever here - "found" is of type "Principal"
                    }
                }
            }

            /// <summary>
            /// Get a string collection of all AD groups found.
            /// </summary>
            /// <returns>Returns all AD Groups</returns>
            public static string[] GetADGroups()
            {
                var result = new List<string>();

                // Get search object, specify filter and scope,  perform search.  
                try
                {
                    var domainContext = new PrincipalContext(ContextType.Domain, "arthrex.local");
                    var byGroup = new GroupPrincipal(domainContext);
                    byGroup.SamAccountName = "*";
                    var pS = new PrincipalSearcher(byGroup);
                    pS.QueryFilter = byGroup;
                    PrincipalSearchResult<Principal> searchResults = pS.FindAll();

                    foreach (var group in searchResults)
                    {
                        result.Add("CN=" + group.SamAccountName);
                    }

                    if (result == null && result.Count == 0)
                    {
                        throw new Exception("No groups found");
                    }
                }
                catch (Exception e)
                {
                    throw e;
                }

                return result.ToArray();
            }

            /// <summary>
            /// GetADUserGroups
            /// </summary>
            /// <param name="userName"></param>
            /// <returns>Returns AD groups for User</returns>
            public static string[] GetADUserGroups(string userName)
            {

                var result = new List<string>();

                // establish domain context
                var domain = new PrincipalContext(ContextType.Domain);

                // find your user
                var user = UserPrincipal.FindByIdentity(domain, userName);

                // if found - grab its groups
                if (user != null)
                {
                    PrincipalSearchResult<Principal> groups = user.GetAuthorizationGroups();

                    // iterate over all groups
                    foreach (Principal p in groups)
                    {
                        // make sure to add only group principals
                        if (p is GroupPrincipal)
                        {
                            result.Add(p.SamAccountName);
                        }
                    }
                }

                return result.ToArray();
            }

            /// <summary>
            /// The get ad group users.
            /// </summary>
            /// <param name="groupName">
            /// The group name.
            /// </param>
            /// <returns>
            /// Returns list of users that belong to a group <see cref="ArrayList"/>.
            /// </returns>
            public static ArrayList GetADGroupUsers(string groupName)
            {
                var search = new DirectorySearcher();
                search.Filter = string.Format("(cn={0})", groupName);
                search.PropertiesToLoad.Add("member");

                var result = search.FindOne();

                var userNames = new ArrayList();
                if (result != null)
                {
                    for (int counter = 0; counter < result.Properties["member"].Count; counter++)
                    {
                        string user = (string)result.Properties["member"][counter];
                        var name = (user.Split(',')[0]).Replace("CN=", "");
                        userNames.Add(name);
                    }
                }

                return userNames;
            }

            /// <summary>
            ///  GetManager
            /// </summary>
            /// <param name="user"></param>
            /// <returns>Returns User Manager</returns>
            public static UserPrincipal GetManager(UserPrincipal user)
            {
                // Validation
                if (user == null)
                {
                    return null;
                }

                UserPrincipal result = null;

                var domainContext = new PrincipalContext(ContextType.Domain);

                // get the DirectoryEntry behind the UserPrincipal object
                var dirEntryForUser = user.GetUnderlyingObject() as DirectoryEntry;
                if (dirEntryForUser != null)
                {
                    // check to see if we have a manager name - if so, grab it
                    if (dirEntryForUser.Properties["manager"] != null && dirEntryForUser.Properties["manager"].Count > 0)
                    {
                        string managerDN = dirEntryForUser.Properties["manager"][0].ToString();

                        // find the manager UserPrincipal via the managerDN
                        result = UserPrincipal.FindByIdentity(domainContext, managerDN);
                    }
                }

                return result;
            }

            /// <summary>
            /// GetUser
            /// </summary>
            /// <param name="fullUsername"></param>
            /// <returns>Returns user info</returns>
            public static UserPrincipal GetUser(string fullUsername)
            {
                string userName = GetFriendlyADUsername(fullUsername);

                // Validation
                if (string.IsNullOrEmpty(userName))
                {
                    return null;
                }

                var domainContext = new PrincipalContext(ContextType.Domain);

                var userPrincipal = UserPrincipal.FindByIdentity(domainContext, userName);

                return userPrincipal;
            }

            /// <summary>
            ///  GetEnumDescription
            /// </summary>
            /// <param name="value"></param>
            /// <returns>Returns Enum Description</returns>
            public static string GetEnumDescription(Enum value)
            {
                FieldInfo fi = value.GetType().GetField(value.ToString());

                DescriptionAttribute[] attributes =
                    (DescriptionAttribute[])fi.GetCustomAttributes(
                    typeof(DescriptionAttribute),
                    false);

                if (attributes != null && attributes.Length > 0)
                    return attributes[0].Description;
                else
                    return value.ToString();
            }

            /// <summary>
            /// Get a user information field from Active Directory
            /// </summary>
            /// <param name="fullUsername"></param>
            /// <param name="infoItem"></param>
            /// <returns>string </returns>
            public static string GetUserInfo(string fullUsername, ADUserInfoItem infoItem)
            {
                var sb = new StringBuilder();

                string userName = GetFriendlyADUsername(fullUsername);

                string attributeName = GetEnumDescription((ADUserInfoItem)(infoItem));


                // Validation
                if (string.IsNullOrEmpty(userName))
                {
                    return string.Empty;
                }

                PrincipalContext domainContext = new PrincipalContext(ContextType.Domain);

                UserPrincipal result = UserPrincipal.FindByIdentity(domainContext, userName);

                if (result != null)
                {
                    var entry = result.GetUnderlyingObject() as DirectoryEntry;

                    // var entry = result.GetDirectoryEntry();
                    if (entry.Properties.Contains(attributeName))
                    {
                        PropertyValueCollection attributeValues = entry.Properties[attributeName];
                        foreach (var value in attributeValues)
                        {
                            sb.Append(value + ",");
                        }

                        if (sb.Length > 0)
                        {
                            sb.Remove(sb.Length - 1, 1);
                        }
                    }
                }

                return sb.ToString();
            }

            /// <summary>
            /// ValidateUserById
            /// </summary>
            /// <param name="userId"></param>
            /// <returns></returns>
            public static string[] GetUserById(string userId)
            {

                string[] UserInfo = null;

                var search = new DirectorySearcher
                {
                    Filter = string.Format("(SAMAccountName={0})", userId)
                };
                search.PropertiesToLoad.Add("sAMAccountName");
                var result = search.FindOne();

                if (result != null)
                {
                    // Get the user AD entry
                    var adEntry = result.GetDirectoryEntry();
                    UserInfo = new[] { adEntry.Properties["samAccountName"].Value.ToString(), adEntry.Properties["name"].Value.ToString(), adEntry.Properties["employeeID"].Value.ToString() };
                }

                return UserInfo;
            }


        /// <summary>
        /// Get a user information field from Active Directory
        /// </summary>
        /// <param name="fullUsername"></param>
        /// <param name="infoItem"></param>
        /// <returns>Dictionary </returns>
        public static Dictionary<string, string> GetUserInfoAll(string fullUsername, List<String> input)
            {
                var userData = new Dictionary<string, string>();
                string userName = GetFriendlyADUsername(fullUsername);

                var search = new DirectorySearcher();

                search.Filter = string.Format("(SAMAccountName={0})", userName);
                search.PropertiesToLoad.AddRange(input.ToArray());
                SearchResult result = search.FindOne();


                if (result != null)
                {
                    DirectoryEntry entry = result.GetDirectoryEntry();
                    foreach (var attributeName in input)
                    {
                        StringBuilder sb = new StringBuilder();
                        if (entry.Properties.Contains(attributeName))
                        {
                            PropertyValueCollection attributeValues = entry.Properties[attributeName];
                            foreach (var value in attributeValues)
                            {
                                if (attributeName != "memberOf")
                                {
                                    sb.Append("," + value.ToString());
                                }
                                else
                                {
                                    sb.Append("," + value.ToString().Split(',')[0].Replace("CN=", string.Empty));
                                }
                            }
                        }

                        var val = sb.ToString();
                        if (val != string.Empty)
                        {
                            val = val.Substring(1);
                        }

                        userData.Add(attributeName, val);
                    }
                }

                return userData;
            }

            /// <summary>
            /// Checks if the AD account of the user is locked.
            /// </summary>
            /// <param name="fullUsername">Username of the user.</param>
            /// <returns>Returns true if the account is locked.</returns>
            public static bool IsAccountLocked(string fullUsername)
            {
                string userName = GetFriendlyADUsername(fullUsername);

                // Validation
                if (string.IsNullOrEmpty(userName))
                {
                    return false;
                }

                UserPrincipal userPrincipal = GetUser(userName);


                return userPrincipal.IsAccountLockedOut();
            }

            /// <summary>
            /// SearchActiveDirectoryUsers
            /// </summary>
            /// <param name="name"></param>
            /// <returns>User Principal</returns>
            public static UserPrincipal[] SearchActiveDirectoryUsers(string name)
            {
                var data = new List<UserPrincipal>();

                var domainContext = new PrincipalContext(ContextType.Domain);
                var user = new UserPrincipal(domainContext);
                user.Name = "*" + name + "*";
                user.EmailAddress = "*@*";
                PrincipalSearcher pS = new PrincipalSearcher();
                pS.QueryFilter = user;
                PrincipalSearchResult<Principal> results = pS.FindAll();

                foreach (var result in results)
                {
                    data.Add(result as UserPrincipal);
                    //data.Add(result.DisplayName);
                }

                return data.ToArray();
            }

            /// <summary>
            /// Check if a user Active Directory credentials are valid
            /// </summary>
            /// <param name="fullUsername">The user's AD account name with our without the domain. Defaults to 'ARTHREX' if not supplied.</param>
            /// <param name="userPassword">The user's AD password.</param>
            /// <returns></returns>
            public static string[] ValidateADUser(string userId, string userPassword)
            {
                string[] UserInfo = null;

                bool isValid = false;

                string userName = userId;
                string userDomain = Domain;

                if (userId.Contains('\\'))
                {
                    string[] parts = userId.Split(new[] { '\\' });
                    userName = parts[1];
                    userDomain = parts[0];
                }

                // create a "principal context" - e.g. your domain 
                var pc = new PrincipalContext(ContextType.Domain, userDomain);

                // validate the credentials
                isValid = pc.ValidateCredentials(userName, userPassword);

                if (isValid)
                {
                   UserInfo = GetUserById(userId);
                }

                return UserInfo;
            }

        


        /// <summary>
        /// Update an AD user with the specified attributes
        /// </summary>
        /// <param name="username">The active directory username wihtout domain</param>
        /// <param name="isActive">Specifies whether the account is active or not.</param>
        /// <param name="title">The job title of the user.</param>
        /// <param name="department">The department the user belongs to.</param>
        /// <param name="company">The company the user belongs to.</param>
        /// <param name="manager">The full name of the manager the user works under.</param>
        /// <param name="firstName">The first name of the user.</param>
        /// <param name="lastName">The last name of the user.</param>
        /// <param name="middleInit">The middle initial of the user.</param>
        /// <param name="preferredName">A preferred or display name for the user.</param>
        /// <param name="employeeNumber">The employee number.</param>
        /// <param name="badgeNumber">The badge number.</param>
        public static void CreateADUser(
                string username,
                bool isActive,
                string title,
                string department,
                string company,
                string manager,
                string firstName,
                string lastName,
                string middleInit,
                string preferredName,
                string employeeNumber,
                string badgeNumber)
            {
                // Validate
                if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(employeeNumber) && string.IsNullOrEmpty(badgeNumber))
                {
                    throw new ArgumentException("No unique identifiers were found: username, employeeNumber, badgeNumber");
                }

                var myLdapConnection = new DirectoryEntry(LdapPath);
                myLdapConnection.AuthenticationType = AuthenticationTypes.Secure;

                var search = new DirectorySearcher(myLdapConnection);

                if (!string.IsNullOrEmpty(username))
                {
                    search.Filter = "(sAMAccountName=" + username + ")";
                }
                else if (!string.IsNullOrEmpty(employeeNumber))
                {
                    search.Filter = "(employeeNumber=" + employeeNumber + ")";
                }
                else
                {
                    search.Filter = "(employeeID=" + badgeNumber + ")";
                }

                SearchResult result = search.FindOne();

                if (result == null)
                {
                    using (var entryToUpdate = new DirectoryEntry(LdapPath))
                    {
                        DirectoryEntry user = entryToUpdate.Children.Add("CN=" + username, "user");
                        user.Properties["sAMAccountName"].Value = username;
                        user.Properties["userAccountControl"].Value = 512;  // normal account

                        // Commit changes
                        entryToUpdate.CommitChanges();
                        entryToUpdate.Close();
                    }
                }
                else
                {
                    throw new Exception("The user provided already exists in Active Directory.  If this you are attempting to update a user, please call UpdateADUser().  The logic is intentionally separated to create new users if not found during an update.");
                }
            }

            /// <summary>
            /// Update an AD user with the specified attributes
            /// </summary>
            /// <param name="username">The active directory username wihtout domain</param>
            /// <param name="isActive">Specifies whether the account is active or not.</param>
            /// <param name="title">The job title of the user.</param>
            /// <param name="department">The department the user belongs to.</param>
            /// <param name="company">The company the user belongs to.</param>
            /// <param name="manager">The full name of the manager the user works under.</param>
            /// <param name="firstName">The first name of the user.</param>
            /// <param name="lastName">The last name of the user.</param>
            /// <param name="middleInit">The middle initial of the user.</param>
            /// <param name="preferredName">A preferred or display name for the user.</param>
            /// <param name="employeeNumber">The employee number.</param>
            /// <param name="badgeNumber">The badge number.</param>
            public static void UpdateADUser(
                string username,
                bool isActive,
                string title,
                string department,
                string company,
                string manager,
                string firstName,
                string lastName,
                string middleInit,
                string preferredName,
                string employeeNumber,
                string badgeNumber)
            {
                // Validate
                if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(employeeNumber) && string.IsNullOrEmpty(badgeNumber))
                {
                    throw new ArgumentException("No unique identifiers were found: username, employeeNumber, badgeNumber");
                }

                var myLdapConnection = new DirectoryEntry(LdapPath);
                myLdapConnection.AuthenticationType = AuthenticationTypes.Secure;

                var search = new DirectorySearcher(myLdapConnection);

                if (!string.IsNullOrEmpty(username))
                {
                    search.Filter = "(sAMAccountName=" + username + ")";
                }
                else if (!string.IsNullOrEmpty(employeeNumber))
                {
                    search.Filter = "(employeeNumber=" + employeeNumber + ")";
                }
                else
                {
                    search.Filter = "(employeeID=" + badgeNumber + ")";
                }

                search.PropertiesToLoad.Add("sAMAccountName");  // username
                search.PropertiesToLoad.Add("title");
                search.PropertiesToLoad.Add("department");
                search.PropertiesToLoad.Add("company");
                search.PropertiesToLoad.Add("manager");
                search.PropertiesToLoad.Add("givenName");
                search.PropertiesToLoad.Add("sn");  // surname (lastname)
                search.PropertiesToLoad.Add("middleName");
                search.PropertiesToLoad.Add("displayName");
                search.PropertiesToLoad.Add("employeeNumber");
                search.PropertiesToLoad.Add("employeeID");

                SearchResult result = search.FindOne();

                if (result != null)
                {
                    // Create new object from search result  
                    DirectoryEntry entryToUpdate = result.GetDirectoryEntry();

                    // Update fields if not empty  
                    if (!string.IsNullOrEmpty(title))
                    {
                        entryToUpdate.Properties["title"].Value = title;
                    }

                    if (!string.IsNullOrEmpty(department))
                    {
                        entryToUpdate.Properties["department"].Value = department;
                    }

                    if (!string.IsNullOrEmpty(company))
                    {
                        entryToUpdate.Properties["company"].Value = company;
                    }

                    if (!string.IsNullOrEmpty(manager))
                    {
                        entryToUpdate.Properties["manager"].Value = manager;
                    }

                    if (!string.IsNullOrEmpty(firstName))
                    {
                        entryToUpdate.Properties["givenName"].Value = firstName;
                    }

                    if (!string.IsNullOrEmpty(lastName))
                    {
                        entryToUpdate.Properties["sn"].Value = lastName;
                    }

                    if (!string.IsNullOrEmpty(middleInit))
                    {
                        entryToUpdate.Properties["middleName"].Value = middleInit;
                    }

                    if (!string.IsNullOrEmpty(preferredName))
                    {
                        entryToUpdate.Properties["displayName"].Value = preferredName;
                    }

                    if (!string.IsNullOrEmpty(employeeNumber))
                    {
                        entryToUpdate.Properties["employeeNumber"].Value = employeeNumber;
                    }

                    if (!string.IsNullOrEmpty(badgeNumber))
                    {
                        entryToUpdate.Properties["employeeID"].Value = badgeNumber;
                    }

                    // Toggle account activity in AD
                    int val = (int)entryToUpdate.Properties["userAccountControl"].Value;
                    if (isActive == true)
                    {
                        entryToUpdate.Properties["userAccountControl"].Value = val & ~0x2;  // ADS_UF_NORMAL_ACCOUNT
                    }
                    else
                    {
                        entryToUpdate.Properties["userAccountControl"].Value = val | 0x2;  // ADS_UF_ACCOUNTDISABLE
                    }

                    // Commit changes
                    entryToUpdate.CommitChanges();
                    entryToUpdate.Close();
                }
                else
                {
                    throw new Exception("The user provided does not exist in Active Directory.  If this is a new user, please call CreateADUser().  The logic is intentionally separated to create new users if not found during an update.");
                }
            }


            /// <summary>
            /// AttributeValuesMultiString
            /// </summary>
            /// <param name="attributeName"></param>
            /// <param name="objectDn"></param>
            /// <param name="valuesCollection"></param>
            /// <param name="recursive"></param>
            /// <returns></returns>
            private ArrayList AttributeValuesMultiString(string attributeName, string objectDn, ArrayList valuesCollection, bool recursive)
            {
                var ent = new DirectoryEntry(objectDn);
                var valueCollection = ent.Properties[attributeName];
                IEnumerator en = valueCollection.GetEnumerator();

                while (en.MoveNext())
                {
                    if (en.Current != null)
                    {
                        if (!valuesCollection.Contains(en.Current.ToString()))
                        {
                            valuesCollection.Add(en.Current.ToString());
                            if (recursive)
                            {
                                this.AttributeValuesMultiString(attributeName, @"LDAP://" + en.Current, valuesCollection, true);
                            }
                        }
                    }
                }

                ent.Close();
                ent.Dispose();
                return valuesCollection;
            }

            #endregion
        }
    }

