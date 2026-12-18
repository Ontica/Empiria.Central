/* Empiria Central *******************************************************************************************
*                                                                                                            *
*  Module   : Files                                        Component : Web Api                               *
*  Assembly : Empiria.Central.WebApi.dll                   Pattern   : Web Api Controller                    *
*  Type     : FileSystemController                         License   : Please read LICENSE.txt file          *
*                                                                                                            *
*  Summary  : Web API used to copy file between folders in diferent locations                                *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Empiria.Storage;
using Empiria.WebApi;
using System.Web.Http;

using Empiria.Central.FilesSystem.UseCases;
using Empiria.Central;

namespace Empiria.File.System.WebApi {

  /// <summary>Web API used to copy file between folders in diferent locations.</summary>
  public class FileSystemController : WebApiController {

    #region Web Apis

    [HttpPost]
    [Route("v2/file-services-sicofin/load-file")]
    public SingleObjectModel ImportFile() {

      InputFile importedFile = base.GetInputFileFromHttpRequest("FileLoad");

      FileImportFields fields = base.GetFormDataFromHttpRequest<FileImportFields>("command");

      using (var usecases = ImportFileUseCases.UseCaseInteractor()) {
        var result = usecases.ImportFile(importedFile, fields);

        return new SingleObjectModel(base.Request, result);
      }

    }

    #endregion Web Apis

  }  // class FileSystemController


}  // namespace Empiria.File.System.WebApi
