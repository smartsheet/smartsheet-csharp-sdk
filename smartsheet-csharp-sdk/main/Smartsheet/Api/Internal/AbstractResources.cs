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

using System;
using System.Collections.Generic;

namespace Smartsheet.Api.Internal
{
    using Api.Internal.Json;
    using Api.Models;
    using System.IO;
    using System.Net;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using HttpEntity = Api.Internal.Http.HttpEntity;
    using HttpMethod = Api.Internal.Http.HttpMethod;
    using HttpRequest = Api.Internal.Http.HttpRequest;
    using HttpResponse = Api.Internal.Http.HttpResponse;
    using Utils = Api.Internal.Utility.Utility;

    /// <summary>
    /// This is the base class of the SmartsheetClient REST API resources.
    /// 
    /// Thread Safety: This class is thread safe because it is immutable and the underlying SmartsheetImpl is thread safe.
    /// </summary>
    public abstract class AbstractResources
    {
        /// <summary>
        /// Error code class for mapping specific error codes to Exceptions
        /// </summary>
        public class ErrorCode
        {
            /// <summary>
            /// The bad request
            /// </summary>
            public static readonly ErrorCode BAD_REQUEST = new ErrorCode(HttpStatusCode.BadRequest, typeof(Api.InvalidRequestException));
            /// <summary>
            /// The not authorized
            /// </summary>
            public static readonly ErrorCode NOT_AUTHORIZED = new ErrorCode(HttpStatusCode.Unauthorized, typeof(Api.AuthorizationException));
            /// <summary>
            /// The forbidden
            /// </summary>
            public static readonly ErrorCode FORBIDDEN = new ErrorCode(HttpStatusCode.Forbidden, typeof(Api.AuthorizationException));
            /// <summary>
            /// The not found
            /// </summary>
            public static readonly ErrorCode NOT_FOUND = new ErrorCode(HttpStatusCode.NotFound, typeof(Api.ResourceNotFoundException));
            /// <summary>
            /// The method not supported
            /// </summary>
            public static readonly ErrorCode METHOD_NOT_SUPPORTED = new ErrorCode(HttpStatusCode.MethodNotAllowed, typeof(Api.InvalidRequestException));
            /// <summary>
            /// The internal server error
            /// </summary>
            public static readonly ErrorCode INTERNAL_SERVER_ERROR = new ErrorCode(HttpStatusCode.InternalServerError, typeof(Api.InvalidRequestException));
            /// <summary>
            /// The service unavailable
            /// </summary>
            public static readonly ErrorCode SERVICE_UNAVAILABLE = new ErrorCode(HttpStatusCode.ServiceUnavailable, typeof(Api.ServiceUnavailableException));

            /// <summary>
            /// Gets an IEnumerable to iterate through the error codes.
            /// </summary>
            /// <value>
            /// The IEnumerable to iterate through the error codes
            /// </value>
            public static IEnumerable<ErrorCode> Values
            {
                get
                {
                    yield return BAD_REQUEST;
                    yield return NOT_AUTHORIZED;
                    yield return FORBIDDEN;
                    yield return NOT_FOUND;
                    yield return METHOD_NOT_SUPPORTED;
                    yield return INTERNAL_SERVER_ERROR;
                    yield return SERVICE_UNAVAILABLE;
                }
            }

            private readonly HttpStatusCode errorCode;
            private readonly Type exceptionClass;

            ErrorCode(HttpStatusCode errorCode, System.Type exceptionClass)
            {
                this.errorCode = errorCode;
                this.exceptionClass = exceptionClass;
            }

            /// <summary>
            /// Gets the error code.
            /// </summary>
            /// <param name="errorNumber"> the error number </param>
            /// <returns> the error code </returns>
            public static ErrorCode getErrorCode(HttpStatusCode errorNumber)
            {
                foreach (ErrorCode code in ErrorCode.Values)
                {
                    if (code.errorCode == errorNumber)
                    {
                        return code;
                    }
                }

                return null;
            }

            /// <summary>
            /// Gets the exception.
            /// </summary>
            /// <returns> the exception </returns>
            /// <exception cref="MemberAccessException"> the instantiation exception </exception>
            /// <exception cre="IllegalAccessException"> the illegal access exception </exception>
            public SmartsheetRestException getException()
            {
                return (SmartsheetRestException)Activator.CreateInstance(exceptionClass);
            }

            /// <summary>
            /// Gets the exception.
            /// </summary>
            /// <param name="error"> the error </param>
            /// <returns> the exception </returns>
            /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
            public SmartsheetRestException getException(Api.Models.Error error)
            {
                object[] args = new object[] { error };
                return (SmartsheetRestException)Activator.CreateInstance(exceptionClass, args);
            }
        }

        /// <summary>
        /// Represents the SmartsheetImpl.
        /// 
        /// It will be initialized in the constructor and will not change afterwards.
        /// </summary>
        protected SmartsheetImpl smartsheet;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="smartsheet"> the SmartsheetClient </param>
        protected internal AbstractResources(SmartsheetImpl smartsheet)
        {
            Utils.ThrowIfNull(smartsheet);

            this.smartsheet = smartsheet;
        }

        /// <summary>
        /// Get a resource from SmartsheetClient REST API.
        /// 
        /// Parameters: - path : the relative path of the resource - objectClass : the resource object class
        /// 
        /// Returns: the resource (note that if there is no such resource, this method will throw ResourceNotFoundException
        /// rather than returning null).
        /// 
        /// Exceptions: -
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource. </param>
        /// <param name="objectClass"> the object class </param>
        /// <returns> the resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual T GetResource<T>(string path, Type objectClass)
        {
            return GetResourceAsync<T>(path, objectClass).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Asynchronously get a resource from SmartsheetClient REST API.
        /// 
        /// Parameters: - 
        ///   path : the relative path of the resource
        ///   objectClass : the resource object class
        ///   cancellationToken : the cancellation token
        /// 
        /// Returns: the resource (note that if there is no such resource, this method will throw ResourceNotFoundException
        /// rather than returning null).
        /// 
        /// Exceptions: -
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource. </param>
        /// <param name="objectClass"> the object class </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual async Task<T> GetResourceAsync<T>(string path, Type objectClass, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path, objectClass);

            if (path == null || path.Length == 0)
            {
                Api.Models.Error error = new Api.Models.Error();
                error.Message = "An empty path was provided.";
                throw new ResourceNotFoundException(error);
            }

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.GET);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            Object obj = null;

            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    try
                    {
                        obj = this.smartsheet.JsonSerializer.deserialize<T>(response.Entity.GetContent());
                    }
                    catch (JsonSerializationException ex)
                    {
                        throw new SmartsheetException(ex);
                    }
                    catch (Newtonsoft.Json.JsonException ex)
                    {
                        throw new SmartsheetException(ex);
                    }
                    catch (IOException ex)
                    {
                        throw new SmartsheetException(ex);
                    }
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return (T)obj;
        }

        /// <summary>
        /// Create a resource using SmartsheetClient REST API.
        /// 
        /// Exceptions: 
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="object"> the object to create </param>
        /// <returns> the created resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual S CreateResource<S, T>(string path, T @object)
        {
            return this.CreateResourceAsync<S, T>(path, @object).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Create a resource using SmartsheetClient REST API.
        /// 
        /// Exceptions: 
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="object"> the object to create </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the created resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual async Task<S> CreateResourceAsync<S, T>(string path, T @object, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path, @object);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.POST);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            request.Entity = serializeToEntity<T>(@object);

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            Object obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    obj = this.smartsheet.JsonSerializer.deserialize<S>(
                        response.Entity.GetContent());
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return (S)obj;
        }

        /// <summary>
        /// Create a resource using SmartsheetClient REST API.
        /// 
        /// Exceptions: 
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="objectClass"> the resource object class </param>
        /// <param name="object"> the object to create </param>
        /// <returns> the created resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual T CreateResource<T>(string path, Type objectClass, T @object)
        {
            return this.CreateResourceAsync<T>(path, objectClass, @object).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Create a resource using SmartsheetClient REST API.
        /// 
        /// Exceptions: 
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="objectClass"> the resource object class </param>
        /// <param name="object"> the object to create </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the created resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal async virtual Task<T> CreateResourceAsync<T>(string path, Type objectClass, T @object, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path, @object);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.POST);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            request.Entity = serializeToEntity<T>(@object);

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            Object obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    obj = this.smartsheet.JsonSerializer.deserializeResult<T>(
                        response.Entity.GetContent()).Result;
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return (T)obj;
        }

        /// <summary>
        /// Create a resource with an attachment.
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="object">the object to create </param>
        /// <param name="file"> the file path </param>
        /// <param name="fileType"> the file type, can be null </param>
        /// <param name="objectType"> the object type to return as </param>
        /// <returns> the created resource </returns>
        /// <exception cref="InvalidOperationException"> if any argument is null, or path is an empty string </exception>
        protected internal virtual T CreateResourceWithAttachment<T>(string path, T @object, string objectType, string file, string fileType)
        {
            return this.CreateResourceWithAttachmentAsync(path, @object, objectType, file, fileType).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Create a resource with an attachment.
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="object">the object to create </param>
        /// <param name="file"> the file path </param>
        /// <param name="fileType"> the file type, can be null </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <param name="objectType"> the object type to return as </param>
        /// <returns> the created resource </returns>
        /// <exception cref="InvalidOperationException"> if any argument is null, or path is an empty string </exception>
        protected async internal virtual Task<T> CreateResourceWithAttachmentAsync<T>(string path, T @object, string objectType, string file, string fileType, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path, @object);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.POST);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            request.Entity = serializeToEntity<T>(@object);
            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, objectType, file, fileType, cancellationToken).ConfigureAwait(false);

            Object obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    obj = this.smartsheet.JsonSerializer.deserializeResult<T>(
                        response.Entity.GetContent()).Result;
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return (T)obj;
        }

        /// <summary>
        /// Update a resource using SmartsheetClient REST API.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource </param>
        /// <param name="objectClass"> the resource object class </param>
        /// <param name="object"> the object to create </param>
        /// <returns> the updated resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual T UpdateResource<T>(string path, Type objectClass, T @object)
        {
            return this.UpdateResourceAsync<T>(path, objectClass, @object).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Asynchronously update a resource using SmartsheetClient REST API.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource </param>
        /// <param name="objectClass"> the resource object class </param>
        /// <param name="object"> the object to create </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the updated resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual async Task<T> UpdateResourceAsync<T>(string path, Type objectClass, T @object, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path, @object);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.PUT);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            request.Entity = serializeToEntity<T>(@object);

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            Object obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    //obj = this.smartsheet.JsonSerializer.DeserializeResult(objectClass, response.Entity.content).RequestResult;
                    obj = this.smartsheet.JsonSerializer.deserializeResult<T>(response.Entity.GetContent()).Result;
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return (T)obj;
        }

        /// <summary>
        /// Update a resource using SmartsheetClient REST API, where the request body type
        /// differs from the response type.
        ///
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <typeparam name="S"> the response resource type </typeparam>
        /// <typeparam name="T"> the request body type </typeparam>
        /// <param name="path"> the relative path of the resource </param>
        /// <param name="object"> the object to send as the request body </param>
        /// <returns> the updated resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual S UpdateResource<S, T>(string path, T @object)
        {
            return this.UpdateResourceAsync<S, T>(path, @object).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Asynchronously update a resource using SmartsheetClient REST API, where the request
        /// body type differs from the response type.
        ///
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <typeparam name="S"> the response resource type </typeparam>
        /// <typeparam name="T"> the request body type </typeparam>
        /// <param name="path"> the relative path of the resource </param>
        /// <param name="object"> the object to send as the request body </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the updated resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual async Task<S> UpdateResourceAsync<S, T>(string path, T @object, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path, @object);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.PUT);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            request.Entity = serializeToEntity<T>(@object);

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            Object obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    obj = this.smartsheet.JsonSerializer.deserializeResult<S>(response.Entity.GetContent()).Result;
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return (S)obj;
        }

        /// <summary>
        /// Partially update a resource using Smartsheet REST API with PATCH method.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource </param>
        /// <param name="body"> the object to create </param>
        /// <returns> the updated resource </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal T1 PatchResource<T1, T2>(string path, T2 body)
        {
            Utils.ThrowIfNull(path);
            Utils.ThrowIfEmpty(path);

            HttpRequest request;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.PATCH);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            request.Entity = serializeToEntity(body);

            HttpResponse response = smartsheet.HttpClient.Request(request);

            Object obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    obj = smartsheet.JsonSerializer.deserialize<T1>(response.Entity.GetContent());
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return (T1)obj;
        }

        /// <summary>
        /// List resources using SmartsheetClient REST API.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <returns> the resources </returns>
        /// <exception cref="SmartsheetException"> if an error occurred during the operation </exception>
        protected internal virtual PaginatedResult<T> ListResourcesWithWrapper<T>(string path)
        {
            return this.ListResourcesWithWrapperAsync<T>(path).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Asynchronously list resources using SmartsheetClient REST API.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the resources </returns>
        /// <exception cref="SmartsheetException"> if an error occurred during the operation </exception>
        protected internal async virtual Task<PaginatedResult<T>> ListResourcesWithWrapperAsync<T>(string path, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.GET);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            PaginatedResult<T> obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    //obj = this.smartsheet.JsonSerializer.DeserializeList(objectClass, response.Entity.content);
                    obj = this.smartsheet.JsonSerializer.DeserializeDataWrapper<T>(response.Entity.GetContent());
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return obj;
        }

        /// <summary>
        /// List resources using SmartsheetClient REST API with token-based pagination.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <returns> the resources with token-based pagination </returns>
        /// <exception cref="SmartsheetException"> if an error occurred during the operation </exception>
        protected internal virtual TokenPaginatedResult<T> ListResourcesWithTokenWrapper<T>(string path)
        {
            return this.ListResourcesWithTokenWrapperAsync<T>(path).GetAwaiter().GetResult();
        }

        /// <summary>
        /// List resources using SmartsheetClient REST API with token-based pagination.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the resources with token-based pagination </returns>
        /// <exception cref="SmartsheetException"> if an error occurred during the operation </exception>
        protected internal async virtual Task<TokenPaginatedResult<T>> ListResourcesWithTokenWrapperAsync<T>(string path, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.GET);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            TokenPaginatedResult<T> obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    obj = this.smartsheet.JsonSerializer.DeserializeTokenDataWrapper<T>(response.Entity.GetContent());
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return obj;
        }

        /// <summary>
        /// List resources using SmartsheetClient REST API.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="objectClass"> the resource object class </param>
        /// <returns> the resources </returns>
        /// <exception cref="SmartsheetException"> if an error occurred during the operation </exception>
        protected internal virtual IList<T> ListResources<T>(string path, Type objectClass)
        {
            return this.ListResourcesAsync<T>(path, objectClass).GetAwaiter().GetResult();
        }

        /// <summary>
        /// List resources using SmartsheetClient REST API.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="objectClass"> the resource object class </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the resources </returns>
        /// <exception cref="SmartsheetException"> if an error occurred during the operation </exception>
        protected async internal virtual Task<IList<T>> ListResourcesAsync<T>(string path, Type objectClass, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path, objectClass);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.GET);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            IList<T> obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    //obj = this.smartsheet.JsonSerializer.DeserializeList(objectClass, response.Entity.content);
                    obj = this.smartsheet.JsonSerializer.deserializeList<T>(response.Entity.GetContent());
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return obj;
        }

        /// <summary>
        /// Delete a resource from SmartsheetClient REST API.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource </param>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual T DeleteResource<T>(string path)
        {
            return this.DeleteResourceAsync<T>(path).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete a resource from SmartsheetClient REST API.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected async internal virtual Task<T> DeleteResourceAsync<T>(string path, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.DELETE);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }
            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);
            Object obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    obj = this.smartsheet.JsonSerializer.deserializeResult<T>(response.Entity.GetContent()).Result;
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return (T)obj;
        }

        /// <summary>
        /// Delete a resource from SmartsheetClient REST API.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource </param>
        /// <param name="objectClass"> the resource object class </param>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual void DeleteResource<T>(string path, Type objectClass)
        {
            this.DeleteResourceAsync<T>(path, objectClass).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Asynchronously delete a resource from SmartsheetClient REST API.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource </param>
        /// <param name="objectClass"> the resource object class </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal async virtual Task DeleteResourceAsync<T>(string path, Type objectClass, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path, objectClass);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.DELETE);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }
            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    this.smartsheet.JsonSerializer.deserializeResult<T>(response.Entity.GetContent());
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();
        }

        /// <summary>
        /// Post an object to SmartsheetClient REST API and receive a list of objects from response.
        /// 
        /// Parameters: - path : the relative path of the resource collections - objectToPost : the object to post -
        /// objectClassToReceive : the resource object class to receive
        /// 
        /// Returns: the object list
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the path </param>
        /// <param name="objectToPost"> the object to post </param>
        /// <param name="objectClassToReceive"> the object class to receive </param>
        /// <returns> the list </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual IList<S> PostAndReceiveList<T, S>(string path, T objectToPost, Type objectClassToReceive)
        {
            return this.PostAndReceiveListAsync<T, S>(path, objectToPost, objectClassToReceive).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Asynchronously post an object to SmartsheetClient REST API and receive a list of objects from response.
        /// 
        /// Parameters: - path : the relative path of the resource collections - objectToPost : the object to post -
        /// objectClassToReceive : the resource object class to receive
        /// 
        /// Returns: the object list
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the path </param>
        /// <param name="objectToPost"> the object to post </param>
        /// <param name="objectClassToReceive"> the object class to receive </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the list </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected async internal virtual Task<IList<S>> PostAndReceiveListAsync<T, S>(string path, T objectToPost, Type objectClassToReceive, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path, objectToPost, objectClassToReceive);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.POST);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            request.Entity = serializeToEntity<T>(objectToPost);

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            IList<S> obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    obj = this.smartsheet.JsonSerializer.deserializeListResult<S>(response.Entity.GetContent()).Result;
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return obj;
        }

        /// <summary>
        /// Put an object to SmartsheetClient REST API and receive a list of objects from response.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="objectToPut"> the object to put </param>
        /// <param name="objectClassToReceive"> the resource object class to receive </param>
        /// <returns> the object list </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual IList<S> PutAndReceiveList<T, S>(string path, T objectToPut, Type objectClassToReceive)
        {
            return this.PutAndReceiveListAsync<T, S>(path, objectToPut, objectClassToReceive).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Asynchronously put an object to SmartsheetClient REST API and receive a list of objects from response.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource collections </param>
        /// <param name="objectToPut"> the object to put </param>
        /// <param name="objectClassToReceive"> the resource object class to receive </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the object list </returns>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual async Task<IList<S>> PutAndReceiveListAsync<T, S>(string path, T objectToPut, Type objectClassToReceive, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(path, objectToPut, objectClassToReceive);
            Utils.ThrowIfEmpty(path);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.PUT);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            request.Entity = serializeToEntity<T>(objectToPut);

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            IList<S> obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    obj = this.smartsheet.JsonSerializer.deserializeListResult<S>(
                        response.Entity.GetContent()).Result;
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return obj;
        }

        /// <summary>
        /// Post a file to an import endpoint
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if any argument is null, or path is an empty string
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="path">endpoint path</param>
        /// <param name="file">file</param>
        /// <param name="contentType">Content-Type of the file</param>
        /// <returns>the object</returns>
        public virtual T ImportFile<T>(string path, string file, string contentType)
        {
            Utils.ThrowIfNull(path, file, contentType);
            Utils.ThrowIfEmpty(path, file, contentType);

            HttpRequest request = null;
            try
            {
                request = CreateHttpRequest(new Uri(smartsheet.BaseURI, path), HttpMethod.POST);
            }
            catch (Exception e)
            {
                throw new SmartsheetException(e);
            }

            request.Headers["Content-Disposition"] = "attachment";
            request.Headers["Content-Type"] = contentType;

            HttpEntity entity = new HttpEntity();
            entity.ContentType = contentType;
            FileInfo fi = new FileInfo(file);
            entity.Content = File.ReadAllBytes(file);
            entity.ContentLength = fi.Length;
            request.Entity = entity;

            HttpResponse response = smartsheet.HttpClient.Request(request);

            Object obj = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    obj = smartsheet.JsonSerializer.deserializeResult<T>(
                        response.Entity.GetContent()).Result;
                    break;
                default:
                    HandleError(response);
                    break;
            }

            smartsheet.HttpClient.ReleaseConnection();

            return (T)obj;
        }

        /// <summary>
        /// Create an HttpRequest.
        /// 
        /// Exceptions: Any exception shall be propagated since it's a private method.
        /// </summary>
        /// <param name="uri"> the URI </param>
        /// <param name="method"> the HttpMethod </param>
        /// <returns> the HTTP request </returns>
        protected internal virtual HttpRequest CreateHttpRequest(Uri uri, HttpMethod method)
        {
            HttpRequest request = new HttpRequest();
            request.Uri = uri;
            request.Method = method;

            // Set authorization header 
            request.Headers = new Dictionary<string, string>();
            request.Headers["Authorization"] = "Bearer " + smartsheet.AccessToken;

            // Set assumed user
            if (smartsheet.AssumedUser != null)
            {
                request.Headers["Assume-User"] = Uri.EscapeDataString(smartsheet.AssumedUser);
            }

            // Set change agent
            if (smartsheet.ChangeAgent != null)
            {
                request.Headers["Smartsheet-Change-Agent"] = Uri.EscapeDataString(smartsheet.ChangeAgent);
            }

            return request;
        }

        /// <summary>
        /// Create the Content-Disposition header value for a file upload.
        /// The file name is URL-encoded, which also prevents header injection.
        /// </summary>
        /// <param name="fileName"> the file name </param>
        /// <returns> the header value </returns>
        internal static string CreateContentDispositionHeader(string fileName)
        {
            return "attachment; filename=\"" + Uri.EscapeDataString(fileName) + "\"";
        }

        /// <summary>
        /// Handles an error HttpResponse (non-200) returned by SmartsheetClient REST API.
        /// 
        /// Exceptions: 
        ///   SmartsheetRestException : the exception corresponding to the error
        /// </summary>
        /// <param name="response"> the HttpResponse </param>
        /// <exception cref="SmartsheetException"> the SmartsheetClient exception </exception>
        protected internal virtual void HandleError(HttpResponse response)
        {

            Api.Models.Error error;
            try
            {
                error = response.Entity == null
                    ? null
                    : this.smartsheet.JsonSerializer.deserialize<Api.Models.Error>(
                        response.Entity.GetContent());
            }
            catch (JsonSerializationException ex)
            {
                throw new SmartsheetException(ex);
            }
            catch (Newtonsoft.Json.JsonException ex)
            {
                throw new SmartsheetException(ex);
            }
            catch (IOException ex)
            {
                throw new SmartsheetException(ex);
            }

            // A body-less or non-JSON error response yields no Error; synthesize one so the
            // status code still maps to a meaningful typed exception instead of an NRE.
            if (error == null)
            {
                error = new Api.Models.Error
                {
                    Message = string.Format("HTTP {0} {1} (no response body)", (int)response.StatusCode, response.StatusCode)
                };
            }

            ErrorCode code = ErrorCode.getErrorCode(response.StatusCode);

            if (code == null)
            {
                throw new SmartsheetRestException(error);
            }

            try
            {
                throw code.getException(error);
            }
            catch (System.ArgumentException ex)
            {
                throw new SmartsheetException(ex);
            }
        }

        /// <summary>
        /// Gets the SmartsheetClient.
        /// </summary>
        /// <returns> the SmartsheetClient </returns>
        public virtual SmartsheetImpl Smartsheet
        {
            get
            {
                return smartsheet;
            }
            set
            {
                this.smartsheet = value;
            }
        }

        /// <summary>
        /// Serializes an object into an entity.
        /// </summary>
        /// <typeparam name="T">Object to Serialize to an Entity</typeparam>
        /// <param name="objectToPost">The object to post.</param>
        /// <returns></returns>
        protected HttpEntity serializeToEntity<T>(T objectToPost)
        {
            HttpEntity entity = new HttpEntity();
            entity.ContentType = "application/json";
            using (StreamWriter writer = new StreamWriter(new MemoryStream()))
            {
                this.smartsheet.JsonSerializer.serialize<T>(objectToPost, writer);
                writer.Flush();
                writer.BaseStream.Position = 0;

                using (BinaryReader reader = new BinaryReader(writer.BaseStream))
                {
                    byte[] serializedData = Utils.ReadAllBytes(reader);
                    entity.Content = serializedData;
                    entity.ContentLength = reader.BaseStream.Length;
                }
            }
            return entity;
        }

        /// <summary>
        /// Attach a file from a stream to a resource.
        /// 
        /// This method reads the stream content from its current position into a byte array and uploads it.
        /// The caller is responsible for ensuring the stream is positioned correctly before calling this method.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if stream or fileName is null
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource </param>
        /// <param name="stream"> the file stream </param>
        /// <param name="fileName"> the file name </param>
        /// <param name="contentType"> the content type, can be null (defaults to "application/octet-stream") </param>
        /// <returns> the Attachment object </returns>
        /// <exception cref="SmartsheetException"> the Smartsheet exception </exception>
        protected Attachment AttachFileFromStream(string path, Stream stream, string fileName, string? contentType)
        {
            return this.AttachFileFromStreamAsync(path, stream, fileName, contentType).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Attach a file from a stream to a resource.
        /// 
        /// This method reads the stream content from its current position into a byte array and uploads it.
        /// The caller is responsible for ensuring the stream is positioned correctly before calling this method.
        /// 
        /// Exceptions:
        ///   IllegalArgumentException : if stream or fileName is null
        ///   InvalidRequestException : if there is any problem with the REST API request
        ///   AuthorizationException : if there is any problem with the REST API authorization (access token)
        ///   ResourceNotFoundException : if the resource cannot be found
        ///   ServiceUnavailableException : if the REST API service is not available (possibly due to rate limiting)
        ///   SmartsheetRestException : if any other REST API related error occurred during the operation
        ///   SmartsheetException : if any other error occurred during the operation
        /// </summary>
        /// <param name="path"> the relative path of the resource </param>
        /// <param name="stream"> the file stream </param>
        /// <param name="fileName"> the file name </param>
        /// <param name="contentType"> the content type, can be null (defaults to "application/octet-stream") </param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns> the Attachment object </returns>
        /// <exception cref="SmartsheetException"> the Smartsheet exception </exception>
        protected async Task<Attachment> AttachFileFromStreamAsync(string path, Stream stream, string fileName, string? contentType, CancellationToken cancellationToken = default)
        {
            Utils.ThrowIfNull(stream, fileName);
            
            if (contentType == null)
            {
                contentType = "application/octet-stream";
            }

            HttpRequest request = CreateHttpRequest(new Uri(this.smartsheet.BaseURI, path), HttpMethod.POST);

            request.Headers["Content-Disposition"] = CreateContentDispositionHeader(fileName);

            HttpEntity entity = new HttpEntity();
            entity.ContentType = contentType;

            // Read stream into byte array
            using (MemoryStream ms = new MemoryStream())
            {
                await stream.CopyToAsync(ms, bufferSize: 81920, cancellationToken).ConfigureAwait(false);
                entity.Content = ms.ToArray();
                entity.ContentLength = ms.Length;
            }

            request.Entity = entity;

            HttpResponse response = await this.smartsheet.HttpClient.RequestAsync(request, cancellationToken).ConfigureAwait(false);

            Attachment attachment = null;
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    attachment = this.smartsheet.JsonSerializer.deserializeResult<Attachment>(
                        response.Entity.GetContent()).Result;
                    break;
                default:
                    HandleError(response);
                    break;
            }

            this.smartsheet.HttpClient.ReleaseConnection();

            return attachment;
        }

        /// <summary>
        /// Asynchronously reads a file into memory.
        /// </summary>
        /// <param name="filePath">The path to the file to read.</param>
        /// <param name="cancellationToken"> the cancellation token </param>
        /// <returns>The file as a byte array.</returns>
        protected async Task<byte[]> ReadFileAsync(string filePath, CancellationToken cancellationToken = default)
        {
            using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true))
            {
                byte[] content = new byte[fileStream.Length];
                
                int offset = 0;
                while (offset < content.Length)
                {
                    int bytesRead = await fileStream.ReadAsync(content, offset, content.Length - offset, cancellationToken).ConfigureAwait(false);
                    if (bytesRead == 0)
                    {
                        throw new EndOfStreamException();
                    }
                    offset += bytesRead;
                }
                return content;
            }
        }
    }
}
