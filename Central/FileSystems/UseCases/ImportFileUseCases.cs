/* Empiria Central *******************************************************************************************
*                                                                                                            *
*  Module   : FileSystems                                Component : Adapters Layer                          *
*  Assembly : Empiria.Central.dll                        Pattern   : Input Fields DTO                        *
*  Type     : FileImportFields                            icense   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Input fields DTO used to create and update files importes fields.                              *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Empiria.Services;
using Empiria.Storage;
using System.IO;

namespace Empiria.Central.FilesSystem.UseCases {

  public class ImportFileUseCases : UseCase {

    #region Constructors and parsers

    protected ImportFileUseCases() {
      // no-op
    }

    static public ImportFileUseCases UseCaseInteractor() {
      return UseCase.CreateInstance<ImportFileUseCases>();
    }

    #endregion Constructors and parsers
    public string ImportFile(InputFile importedFile, FileImportFields fields) {

      Assertion.Require(fields, "fields");
      Assertion.Require(importedFile, "importedFile");

      FileInfo fileImportedInfo = FileUtilities.SaveFile(importedFile);
      fields.FileName = fileImportedInfo.FullName;

      //var fileImport = new FileImport(fields);
      //fileImport.Save();

      return fields.FileName;
    }
  }
} // Empiria.Central.FilesSystem.UseCases 