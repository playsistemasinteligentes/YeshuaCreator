import { diagnosticCaptureEnabled, recordDiagnosticAction } from '../diagnostic-session.js?v=20261210-reproduction01';
import {
    initActionModal,
    showActionModal,
    loadActionContent
} from "./actionModal.js";
import { runCrudExtension } from "../extensions.js";

export async function setupCrudActions(metadata, getFormData) {



    await initActionModal();

    const btnSave = document.getElementById("btn-save");
    if (!btnSave) return;

    const actionsContainer = btnSave.parentElement;
    if (runCrudExtension("replaceActions", { metadata, getFormData, actionsContainer }) === true) return;

    // evita duplicação
    if (document.getElementById("btn-action-audio")) {
        runCrudExtension("afterSetupActions", { metadata, getFormData, actionsContainer });
        return;
    }

    // 🔥 teu IF simples
    //if (metadata?.endpoints?.read === "/Sessoes/ReadSessoes") {

    if (true) {

        const btn = document.createElement("button");
        btn.id = "btn-action-audio";
        btn.textContent = "🎙️ Gravar";
        btn.className = "bg-purple-600 hover:bg-purple-700 text-white px-4 py-2 rounded ml-2";

        btn.onclick = async () => {
            if (diagnosticCaptureEnabled()) recordDiagnosticAction('DeclaredAction', { actionName: 'RecordAudio', entity: metadata?.entityName });

            const data = getFormData ? getFormData() : {};

            showActionModal();

            await loadActionContent(
                "components/recording/audio.html",
                {
                    metaData: data
                }
            );
        };

        actionsContainer.appendChild(btn);
    }

    runCrudExtension("afterSetupActions", { metadata, getFormData, actionsContainer });
}
