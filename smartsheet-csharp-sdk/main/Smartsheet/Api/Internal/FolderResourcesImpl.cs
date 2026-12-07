//    #[license]
//    SmartsheetClient SDK for C#
//    %%
//    Copyright (C) 2014 SmartsheetClient
//    %%
//    Licensed under the Apache License, Version 2.0 (the "License");
//    you may not use this file except in compliance with the License.
//    You may obtain a copy of the License at
//
//            http://www.apache.org/licenses/LICENSE-2.0
//
//    Unless required by applicable law or agreed to in writing, software
//    distributed under the License is distributed on an "AS IS" BASIS,
//    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//    See the License for the specific language governing permissions and
//    limitations under the License.
//    %[license]

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Smartsheet.Api.Internal
{
    using Api.Models;
    using Smartsheet.Api.Internal.Util;
    using System;

    /// <summary>
    /// This is the implementation of the FolderResources.
    ///
    /// Thread Safety: This class is thread safe because it is immutable and its base class is thread safe.
    /// </summary>
    public class FolderResourcesImpl : AbstractResources, FolderResources
    {
        private FolderSheetResources sheets;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="smartsheet"> the SmartsheetImpl </param>
        /// <exception cref="InvalidOperationException">if any argument is null</exception>
        public FolderResourcesImpl(SmartsheetImpl smartsheet)
            : base(smartsheet)
        {
            this.sheets = new FolderSheetResourcesImpl(smartsheet);
        }

        /// <summary>
        /// <para>Updates a folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method: PUT /folders/{folderId}</para>
        /// </summary>
        /// <param name="folder"> the folder to update </param>
        /// <returns> the updated folder (note that if there is no such folder, this method will throw Resource Not Found
        /// Exception rather than returning null). </returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual Folder UpdateFolder(Folder folder)
        {
            return this.UpdateFolderAsync(folder).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <para>Asynchronously updates a folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method: PUT /folders/{folderId}</para>
        /// </summary>
        /// <param name="folder"> the folder to update </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the updated folder (note that if there is no such folder, this method will throw Resource Not Found
        /// Exception rather than returning null). </returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual async Task<Folder> UpdateFolderAsync(Folder folder, CancellationToken cancellationToken = default)
        {
            return await this.UpdateResourceAsync<Folder>("folders/" + folder.Id, typeof(Folder), folder, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>Deletes a folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method:<br />
        /// DELETE /folders/{folderId}</para>
        /// </summary>
        /// <param name="folderId"> the folder Id </param>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual void DeleteFolder(long folderId)
        {
            this.DeleteFolderAsync(folderId).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <para>Deletes a folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method:<br />
        /// DELETE /folders/{folderId}</para>
        /// </summary>
        /// <param name="folderId"> the folder Id </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual async Task DeleteFolderAsync(long folderId, CancellationToken cancellationToken = default)
        {
            await this.DeleteResourceAsync<Folder>("folders/" + folderId, typeof(Folder), cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>Creates a Folder in the specified Folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method:<br />
        /// POST /folders/{folderId}/folders</para>
        /// </summary>
        /// <param name="folderId"> the parent folder Id </param>
        /// <param name="folder"> the folder to create </param>
        /// <returns> the created folder </returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual Folder CreateFolder(long folderId, Folder folder)
        {
            return this.CreateFolderAsync(folderId, folder).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <para>Creates a Folder in the specified Folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method:<br />
        /// POST /folders/{folderId}/folders</para>
        /// </summary>
        /// <param name="folderId"> the parent folder Id </param>
        /// <param name="folder"> the folder to create </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the created folder </returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual async Task<Folder> CreateFolderAsync(long folderId, Folder folder, CancellationToken cancellationToken = default)
        {
            return await this.CreateResourceAsync<Folder>("folders/" + folderId + "/folders", typeof(Folder), folder, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>Creates a copy of the specified Folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method:<br />
        /// POST /folders/{folderId}/copy</para>
        /// </summary>
        /// <param name="folderId"> the folder Id </param>
        /// <param name="destination"> the destination to copy to </param>
        /// <param name="include"> the elements to copy. Note: Cell history will not be copied, regardless of which include parameter values are specified.</param>
        /// <param name="skipRemap"> the references to NOT re-map for the newly created folder
        /// <para>
        /// If “cellLinks” is specified in the skipRemap parameter value, the cell links within the newly created folder will continue to point to the original source sheets.
        /// If “reports” is specified in the skipRemap parameter value, the reports within the newly created folder will continue to point to the original source sheets.
        /// </para>
        /// </param>
        /// <returns> the created folder </returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual Folder CopyFolder(long folderId, ContainerDestination destination, IEnumerable<FolderCopyInclusion>? include, IEnumerable<FolderRemapExclusion>? skipRemap)
        {
            return this.CopyFolderAsync(folderId, destination, include, skipRemap).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <para>Asynchronously creates a copy of the specified Folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method:<br />
        /// POST /folders/{folderId}/copy</para>
        /// </summary>
        /// <param name="folderId"> the folder Id </param>
        /// <param name="destination"> the destination to copy to </param>
        /// <param name="include"> the elements to copy. Note: Cell history will not be copied, regardless of which include parameter values are specified.</param>
        /// <param name="skipRemap"> the references to NOT re-map for the newly created folder
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <para>
        /// If “cellLinks” is specified in the skipRemap parameter value, the cell links within the newly created folder will continue to point to the original source sheets.
        /// If “reports” is specified in the skipRemap parameter value, the reports within the newly created folder will continue to point to the original source sheets.
        /// </para>
        /// </param>
        /// <returns> the created folder </returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual async Task<Folder> CopyFolderAsync(long folderId, ContainerDestination destination, IEnumerable<FolderCopyInclusion>? include, IEnumerable<FolderRemapExclusion>? skipRemap, CancellationToken cancellationToken = default)
        {
            IDictionary<string, string> parameters = new Dictionary<string, string>();
            if (include != null)
            {
                parameters.Add("include", QueryUtil.GenerateCommaSeparatedList(include));
            }
            if (skipRemap != null)
            {
                parameters.Add("skipRemap", QueryUtil.GenerateCommaSeparatedList(skipRemap));
            }

            RequestResult<Folder> copiedFolderResult = await this.CreateResourceAsync<RequestResult<Folder>, ContainerDestination>(QueryUtil.GenerateUrl("folders/" + folderId + "/copy", parameters), destination, cancellationToken).ConfigureAwait(false);
            return copiedFolderResult.Result;
        }

        /// <summary>
        /// <para>Moves the specified Folder to another location.</para>
        /// <para>It mirrors to the following Smartsheet REST API method:<br />
        /// POST /folders/{folderId}/move</para>
        /// </summary>
        /// <param name="folderId"> the folder Id </param>
        /// <param name="destination"> the destination to copy to </param>
        /// <returns> the moved folder </returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual Folder MoveFolder(long folderId, ContainerDestination destination)
        {
            return this.MoveFolderAsync(folderId, destination).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <para>Asynchronously moves the specified Folder to another location.</para>
        /// <para>It mirrors to the following Smartsheet REST API method:<br />
        /// POST /folders/{folderId}/move</para>
        /// </summary>
        /// <param name="folderId"> the folder Id </param>
        /// <param name="destination"> the destination to copy to </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the moved folder </returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual async Task<Folder> MoveFolderAsync(long folderId, ContainerDestination destination, CancellationToken cancellationToken = default)
        {
            RequestResult<Folder> movedFolderResult = await this.CreateResourceAsync<RequestResult<Folder>, ContainerDestination>("folders/" + folderId + "/move", destination, cancellationToken).ConfigureAwait(false);
            return movedFolderResult.Result;
        }

        /// <summary>
        /// <para>Return the SheetResources object that provides access to Sheet resources associated with Folder resources.</para>
        /// </summary>
        /// <returns> the SheetResources object </returns>
        public virtual FolderSheetResources SheetResources
        {
            get { return this.sheets; }
        }

        /// <summary>
        /// <para>Gets a page of a folder's children of the specified type.</para>
        /// <para>It mirrors to the following Smartsheet REST API method: GET /folders/{folderId}/children</para>
        /// </summary>
        /// <param name="folderId">the folder id</param>
        /// <param name="childrenResourceTypes">A comma-separated list of the child types to include in the response</param>
        /// <param name="include">A comma-separated list of optional elements to include in the response</param>
        /// <param name="numericDates">If true, dates are accepted and returned in Unix epoch time. Default is false, which means ISO-8601 format</param>
        /// <param name="accessApiLevel">Allows COMMENTER access for inputs and return values. For backwards-compatibility, VIEWER is the default</param>
        /// <param name="lastKey">The lastKey token returned from the previous page of results</param>
        /// <param name="maxItems">The maximum number of items to return in the response (default: 100, min: 100, max: 500)</param>
        /// <returns>An object containing the items and a pagination token if additional results exist. If <paramref name="childrenResourceTypes"/> is specified, the items are restricted to those types; otherwise, the collection may contain a mix of <see cref="Folder"/>, <see cref="Sheet"/>, <see cref="Report"/>, <see cref="Sight"/>, or <see cref="Template"/> instances.</returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual TokenPaginatedResult<object> GetFolderChildren(long folderId, IEnumerable<ChildrenResourceType>? childrenResourceTypes, IEnumerable<ChildrenInclusion>? include, bool? numericDates, int? accessApiLevel, string? lastKey, int? maxItems)
        {
            return this.GetFolderChildrenAsync(folderId, childrenResourceTypes, include, numericDates, accessApiLevel, lastKey, maxItems).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <para>Gets a page of a folder's children of the specified type.</para>
        /// <para>It mirrors to the following Smartsheet REST API method: GET /folders/{folderId}/children</para>
        /// </summary>
        /// <param name="folderId">the folder id</param>
        /// <param name="childrenResourceTypes">A comma-separated list of the child types to include in the response</param>
        /// <param name="include">A comma-separated list of optional elements to include in the response</param>
        /// <param name="numericDates">If true, dates are accepted and returned in Unix epoch time. Default is false, which means ISO-8601 format</param>
        /// <param name="accessApiLevel">Allows COMMENTER access for inputs and return values. For backwards-compatibility, VIEWER is the default</param>
        /// <param name="lastKey">The lastKey token returned from the previous page of results</param>
        /// <param name="maxItems">The maximum number of items to return in the response (default: 100, min: 100, max: 500)</param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns>An object containing the items and a pagination token if additional results exist. If <paramref name="childrenResourceTypes"/> is specified, the items are restricted to those types; otherwise, the collection may contain a mix of <see cref="Folder"/>, <see cref="Sheet"/>, <see cref="Report"/>, <see cref="Sight"/>, or <see cref="Template"/> instances.</returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual async Task<TokenPaginatedResult<object>> GetFolderChildrenAsync(long folderId, IEnumerable<ChildrenResourceType>? childrenResourceTypes, IEnumerable<ChildrenInclusion>? include, bool? numericDates, int? accessApiLevel, string? lastKey, int? maxItems, CancellationToken cancellationToken = default)
        {
            IDictionary<string, string> parameters = new Dictionary<string, string>();

            if (childrenResourceTypes != null)
            {
                parameters.Add("childrenResourceTypes", QueryUtil.GenerateCommaSeparatedList(childrenResourceTypes));
            }
            if (include != null)
            {
                parameters.Add("include", QueryUtil.GenerateCommaSeparatedList(include));
            }
            if (numericDates.HasValue)
            {
                parameters.Add("numericDates", numericDates.ToString());
            }
            if (accessApiLevel.HasValue)
            {
                parameters.Add("accessApiLevel", accessApiLevel.ToString());
            }
            if (!string.IsNullOrEmpty(lastKey))
            {
                parameters.Add("lastKey", lastKey);
            }
            if (maxItems.HasValue)
            {
                parameters.Add("maxItems", maxItems.ToString());
            }

            // First deserialize into ChildResource, then convert to specific types
            var childResourceResult = await this.ListResourcesWithTokenWrapperAsync<ChildResource>(QueryUtil.GenerateUrl("folders/" + folderId + "/children", parameters), cancellationToken).ConfigureAwait(false);

            // Convert ChildResource objects to their specific types
            var convertedData = new List<object>();
            if (childResourceResult.Data != null)
            {
                foreach (var childResource in childResourceResult.Data)
                {
                    convertedData.Add(ChildResource.ConvertToSpecificType(childResource));
                }
            }

            return new TokenPaginatedResult<object>
            {
                Data = convertedData,
                LastKey = childResourceResult.LastKey
            };
        }

        /// <summary>
        /// <para>Gets the metadata of a folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method: GET /folders/{folderId}/metadata</para>
        /// </summary>
        /// <param name="folderId">the folder id</param>
        /// <param name="include">A comma-separated list of optional elements to include in the response</param>
        /// <param name="numericDates">If true, dates are accepted and returned in Unix epoch time. Default is false, which means ISO-8601 format</param>
        /// <returns>The metadata of a folder</returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual Folder GetFolderMetadata(long folderId, IEnumerable<FolderInclusion>? include, bool? numericDates)
        {
            return this.GetFolderMetadataAsync(folderId, include, numericDates).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <para>Gets the metadata of a folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method: GET /folders/{folderId}/metadata</para>
        /// </summary>
        /// <param name="folderId">the folder id</param>
        /// <param name="include">A comma-separated list of optional elements to include in the response</param>
        /// <param name="numericDates">If true, dates are accepted and returned in Unix epoch time. Default is false, which means ISO-8601 format</param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns>The metadata of a folder</returns>
        /// <exception cref="System.InvalidOperationException"> if any argument is null or empty string </exception>
        /// <exception cref="InvalidRequestException"> if there is any problem with the REST API request </exception>
        /// <exception cref="AuthorizationException"> if there is any problem with  the REST API authorization (access token) </exception>
        /// <exception cref="ResourceNotFoundException"> if the resource cannot be found </exception>
        /// <exception cref="ServiceUnavailableException"> if the REST API service is not available (possibly due to rate limiting) </exception>
        /// <exception cref="SmartsheetException"> if there is any other error during the operation </exception>
        public virtual async Task<Folder> GetFolderMetadataAsync(long folderId, IEnumerable<FolderInclusion>? include, bool? numericDates, CancellationToken cancellationToken = default)
        {
            IDictionary<string, string> parameters = new Dictionary<string, string>();

            if (include != null)
            {
                parameters.Add("include", QueryUtil.GenerateCommaSeparatedList(include));
            }
            if (numericDates.HasValue)
            {
                parameters.Add("numericDates", numericDates.ToString());
            }

            return await this.GetResourceAsync<Folder>(QueryUtil.GenerateUrl("folders/" + folderId + "/metadata", parameters), typeof(Folder), cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// <para>Gets the path (workspace/folder hierarchy) of the specified folder.</para>
        /// <para>It mirrors to the following Smartsheet REST API method: GET /folders/{folderId}/path</para>
        /// </summary>
        /// <param name="folderId"> the folder Id </param>
        /// <returns> a FolderPathNode representing the workspace root, with nested folders down to the target folder </returns>
        public virtual FolderPathNode GetFolderPath(long folderId)
        {
            return this.GetFolderPathAsync(folderId).GetAwaiter().GetResult();
        }

        /// <summary>
        /// <para>Gets the path (workspace/folder hierarchy) of the specified folder asynchronously.</para>
        /// <para>It mirrors to the following Smartsheet REST API method: GET /folders/{folderId}/path</para>
        /// </summary>
        /// <param name="folderId"> the folder Id </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> a FolderPathNode representing the workspace root, with nested folders down to the target folder </returns>
        public virtual async Task<FolderPathNode> GetFolderPathAsync(long folderId, CancellationToken cancellationToken = default)
        {
            return await this.GetResourceAsync<FolderPathNode>("folders/" + folderId + "/path", typeof(FolderPathNode), cancellationToken).ConfigureAwait(false);
        }
    }

}