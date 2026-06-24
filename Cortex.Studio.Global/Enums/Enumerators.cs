namespace Cortex.Studio.Global.Enums;

#region Code Generator 

public enum ETypeDatabase
{
    SqlServer,
    MySql,
    Sqlite,
    PostgreSql,
    Oracle,
    MariaDb,
    MsAccess,
    Firebird,
    MongoDb
}

public enum ETypeDatabaseUsage
{
    UserData,
    AppData,
    Ai,
    Backup
}

public enum ETypeComponent
{
    AtAccordion,
    AtAdvancedGridTable,
    AtAvatar,
    AtBadge,
    AtBottomSheet,
    AtBreadcrumb,
    AtButton,
    AtButtonGroup,
    AtCard,
    AtCellEdit,
    AtChartWrapper,
    AtChat,
    AtCheckList,
    AtCheckbox,
    AtCheckboxGroup,
    AtChip,
    AtColumnFilter,
    AtContextMenu,
    AtDashboard,
    AtDataList,
    AtDateTimePicker,
    AtDialogModal,
    AtDivider,
    AtDragDropZone,
    AtDrawer,
    AtDropdownMenu,
    AtEmptyState,
    AtFieldSet,
    AtFileUpload,
    AtFilter,
    AtFormFieldWrapper,
    AtFormSection,
    AtGachapon,
    AtGantt,
    AtGridTable,
    AtGridToolbar,
    AtHamburguerMenu,
    AtIconButton,
    AtInput,
    AtKanban,
    AtLinkButton,
    AtMapInterface,
    AtMarquee,
    AtMegaMenu,
    AtMenu,
    AtMessage,
    AtModelView,
    AtOrbitalMenu,
    AtPaginator,
    AtPopover,
    AtProgressBar,
    AtRadio,
    ATRadioGroup,
    ATRelation,
    ATRowExpansion,
    ATSearch,
    ATSelectBox,
    ATSidenav,
    ATSkeletonLoader,
    ATSlider,
    ATSnackbar,
    ATSplitButton,
    ATStatisticCard,
    ATStepper,
    ATTabForm,
    ATTabItem,
    ATTableSortHeader,
    ATToggleSwitch,
    ATToolTip,
    ATToolbar,
    ATTreeTable,
    ATTreeView,
    ATWorkflow,
}

public enum EDefaultGeneratorStorageKeys
{
    ProjectsBaseDir,
    DefaultProjectPrefix,
    ProjectGeneratorConfigs,
    CodeGeneratorConfigs,
}

public enum EPackageMetadataKeys
{
    AngularFormsPath,
    FlutterFormsPath,
    ReactFormsPath,
    TablesPath
}

public enum EPlatform
{
    All,
    Web,
    Mobile
}

public enum ECxTemplateType
{
    Class,
    Page
}

public enum ETemplateOrigin
{
    User,
    System,
    Comunity
}

public enum ESystemClassTemplatesNames
{
    Usuario
}

public enum ECxTemplateActionType
{
    CreateFolder,
    WriteFile,
    GenerateCsharpClass,
    GenerateCsharpPartialClass,
    GenerateAngularPage,
    GenerateAngularRoute,
    GenerateWebApiController,
    AddPackage,
    RunCommand,
    RunGitCommand
}

#endregion

#region Documents

public enum ECxDocumentFileType
{
    Unknown,
    Pdf,
    Word,
    Excel,
    PowerPoint,
    Text,
    Csv,
    Json,
    Xml,
    Image,
    Html,
    Markdown
}

public enum ECxDocumentOperationType
{
    Convert,
    Normalize,
    Merge,
    Split,
    ExtractPages,
    Rename,
    Compress,
    Protect,
    Unlock,
    ReadMetadata
}

public enum ECxDocumentOutputFormat
{
    SameAsOriginal,
    Pdf,
    Docx,
    Xlsx,
    Pptx,
    Txt,
    Csv,
    Json,
    Xml,
    Html,
    Markdown,
    Png,
    Jpg
}

public enum ECxDocumentJobStatus
{
    Draft,
    Pending,
    Running,
    Completed,
    CompletedWithWarnings,
    Failed,
    Cancelled
}

public enum ECxDocumentRuleType
{
    RemoveExtraSpaces,
    NormalizeFileName,
    NormalizeTitle,
    RemoveBlankPages,
    ConvertToPdf,
    ExtractText,
    FixEncoding,
    ApplyHeader,
    ApplyFooter,
    ApplyWatermark,
    Custom,
    AbntFileName,
    FormatAbntDocxContent
}

#endregion

#region Project Management

public enum ECxProjetoServicoStatus
{
    Rascunho,
    Planejado,
    EmAndamento,
    Pausado,
    EmHomologacao,
    AguardandoCliente,
    AguardandoTerceiros,
    Concluido,
    Cancelado,
    Arquivado
}

public enum ECxProjetoServicoTipo
{
    Interno,
    Cliente,
    Produto,
    Implantacao,
    Manutencao,
    Consultoria,
    Correcao,
    Evolucao,
    Migracao,
    Documentacao,
    Suporte,
    Outro
}

public enum ECxPrioridade
{
    Baixa,
    Media,
    Alta,
    Critica
}

public enum ECxSeveridade
{
    Baixa,
    Media,
    Alta,
    Critica,
    Bloqueante
}

public enum ECxTarefaStatus
{
    ADefinir,
    Pendente,
    EmAndamento,
    EmRevisao,
    AguardandoValidacao,
    Concluida,
    Cancelada,
    Bloqueada
}

public enum ECxPendenciaStatus
{
    Aberta,
    EmAnalise,
    EmAndamento,
    AguardandoCliente,
    AguardandoTerceiros,
    Resolvida,
    Cancelada,
    Reaberta
}

public enum ECxEscopoStatus
{
    Proposto,
    Aprovado,
    EmExecucao,
    Entregue,
    Cancelado,
    ForaDoEscopo
}

public enum ECxMarcoStatus
{
    Planejado,
    EmAndamento,
    Atingido,
    Atrasado,
    Cancelado
}

public enum ECxPontoSensivelStatus
{
    Identificado,
    EmMonitoramento,
    Mitigado,
    Ocorreu,
    Encerrado
}

public enum ECxPontoSensivelTipo
{
    Tecnico,
    Prazo,
    Custo,
    Cliente,
    Terceiro,
    DependenciaExterna,
    Segurança,
    Performance,
    Dados,
    Escopo,
    Outro
}

public enum ECxHistoricoTipo
{
    Criacao,
    Atualizacao,
    AlteracaoStatus,
    Comentario,
    AnexoAdicionado,
    TarefaCriada,
    TarefaAtualizada,
    PendenciaCriada,
    PendenciaAtualizada,
    EscopoAlterado,
    MarcoAlterado,
    PontoSensivelAlterado,
    ProjetoDesenvolvimentoVinculado,
    ProjetoDesenvolvimentoRemovido,
    DocumentoVinculado,
    Customizado
}

public enum ECxAnexoTipo
{
    Documento,
    Imagem,
    Planilha,
    Pdf,
    Codigo,
    Link,
    Evidencia,
    Contrato,
    Outro
}

public enum ECxOrigemRegistro
{
    Manual,
    Sistema,
    Importacao,
    GeradorCodigo,
    Documentos,
    Integracao,
    Api
}

#endregion

#region Notifier

public enum CxMessageType
{
    Success,
    Error,
    Warning,
    Info
}

#endregion