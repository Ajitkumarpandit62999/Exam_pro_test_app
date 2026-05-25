(() => {
    const root = document.querySelector("[data-exam-attempt]");
    if (!root) return;

    const attemptId = Number(root.dataset.attemptId);
    let remaining = Number(root.dataset.remainingSeconds);
    const logUrl = root.dataset.logUrl;
    const saveUrl = root.dataset.saveUrl;
    const submitForm = document.getElementById("submitExamForm");
    const token = document.querySelector("input[name='__RequestVerificationToken']")?.value;
    const warningModal = new bootstrap.Modal(document.getElementById("warningModal"));
    const warningText = document.getElementById("warningText");
    const timer = document.getElementById("timer");
    let currentIndex = 0;
    let logging = false;

    const questions = [...document.querySelectorAll("[data-question-panel]")];
    const palette = [...document.querySelectorAll("[data-question-jump]")];

    function showQuestion(index) {
        currentIndex = Math.max(0, Math.min(index, questions.length - 1));
        questions.forEach((q, i) => q.classList.toggle("d-none", i !== currentIndex));
        palette.forEach((p, i) => p.classList.toggle("btn-primary", i === currentIndex));
    }

    async function postJson(url, body) {
        const response = await fetch(url, {
            method: "POST",
            headers: { "Content-Type": "application/json", "RequestVerificationToken": token ?? "" },
            body: JSON.stringify(body)
        });
        return response.json();
    }

    async function saveCurrent(markForReview) {
        const panel = questions[currentIndex];
        const questionId = Number(panel.dataset.questionId);
        const selected = panel.querySelector("input[type='radio']:checked")?.value ?? null;
        await postJson(saveUrl, { attemptId, questionId, selectedOption: selected, isMarkedForReview: markForReview });
        palette[currentIndex].classList.toggle("btn-warning", markForReview);
        if (selected) palette[currentIndex].classList.add("btn-success");
    }

    async function logActivity(type, description) {
        if (logging) return;
        logging = true;
        const result = await postJson(logUrl, { attemptId, activityType: type, activityDescription: description });
        warningText.textContent = description;
        warningModal.show();
        if (result.shouldAutoSubmit) submitForm.submit();
        setTimeout(() => logging = false, 1200);
    }

    document.addEventListener("visibilitychange", () => {
        if (document.hidden) logActivity("TabSwitch", "Tab switch or page hide detected.");
    });
    window.addEventListener("blur", () => logActivity("WindowBlur", "Window focus was lost during the exam."));
    document.addEventListener("fullscreenchange", () => {
        if (!document.fullscreenElement) logActivity("FullscreenExit", "Fullscreen mode was exited.");
    });
    document.addEventListener("contextmenu", e => e.preventDefault());
    document.addEventListener("copy", e => e.preventDefault());
    document.addEventListener("paste", e => e.preventDefault());
    document.addEventListener("cut", e => e.preventDefault());

    document.getElementById("nextBtn")?.addEventListener("click", async () => { await saveCurrent(false); showQuestion(currentIndex + 1); });
    document.getElementById("prevBtn")?.addEventListener("click", () => showQuestion(currentIndex - 1));
    document.getElementById("reviewBtn")?.addEventListener("click", async () => { await saveCurrent(true); showQuestion(currentIndex + 1); });
    palette.forEach((button, index) => button.addEventListener("click", () => showQuestion(index)));

    setInterval(() => {
        remaining -= 1;
        const minutes = Math.floor(remaining / 60).toString().padStart(2, "0");
        const seconds = Math.max(0, remaining % 60).toString().padStart(2, "0");
        timer.textContent = `${minutes}:${seconds}`;
        if (remaining <= 0) submitForm.submit();
    }, 1000);

    showQuestion(0);
    document.documentElement.requestFullscreen?.().catch(() => {});
})();
