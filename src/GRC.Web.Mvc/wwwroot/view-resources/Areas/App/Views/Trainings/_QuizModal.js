ï»¿(function ($) {
    app.modals.QuizModal = function () {

      	

        this.init = function (modalManager) {
            debugger
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modalId = _modalManager.getModalId();
            generateQuestionPool();

     

        
        };

        // DOM Elements - now using ASP.NET Zero modal selectors
        var quizForm = $('#quizForm');
        var questionsContainer = $('#questionsContainer');
        var submitQuizBtn = $('#submitQuizBtn');
        var retakeQuizBtn = $('#retakeQuizBtn');
        var viewHistoryBtn = $('#viewHistoryBtn');
        var startNewQuizBtn = $('#startNewQuizBtn');
        var resultsDetails = $('#resultsDetails');
        var attemptLog = $('#attemptLog');
        var noQuizAvailable = $('#noQuizAvailable');
        var tabs = $('.nav-tabs .nav-link');
        var tabContents = $('.tab-pane');

        // Quiz state
        let currentQuestions = [];
        let questionPool = []; // Pool of 15-20 questions
        let attemptHistory = [];
        let currentAttempt = 0;
        const passingPercentage = 80;
        let resultsChart = null;
        const questionsPerAttempt = 5;

        // Event Listeners - using jQuery for ASP.NET Zero compatibility
        $(document).on('click', '#startQuizBtn', startQuiz);
        quizForm.on('submit', submitQuiz);
        retakeQuizBtn.on('click', retakeQuiz);
        viewHistoryBtn.on('click', () => switchToTab('history'));
        startNewQuizBtn.on('click', startQuiz);

        tabs.on('click', function (e) {
            e.preventDefault();
            const tabId = $(this).attr('href'); // Get the href attribute to target the tab
            switchToTab(tabId.substring(1)); // Remove the '#' and switch tab
        });

        async function initializeQuestionPool() {
            try {
                questionPool = await generateQuestionPool();
                debugger;

                if (questionPool.length < 5) {
                    noQuizAvailable.show();
                    $('#startQuizBtn').hide();
                    return false;
                }

                return true;
            } catch (error) {
                console.error('Error initializing question pool:', error);
                noQuizAvailable.show();
                $('#startQuizBtn').hide();
                return false;
            }
        }

        async function generateQuestionPool() {
            debugger;
            const quizquestions = localStorage.getItem('questions') != null ? localStorage.getItem('questions') : $("#QuizQuestion").val();
            if (quizquestions) {
                return JSON.parse(quizquestions);
            }

            return new Promise((resolve, reject) => {
                $.ajax({
                    type: "POST",
                    dataType: 'json',
                    url: abp.appPath + 'App/Trainings/PostGenerateQuestions',
                    data: { Id: "@ViewBag.Id", Path: "@ViewBag.Path" },
                    success: function (questions) {
                        debugger;
                        localStorage.setItem('questions', JSON.stringify(questions.result));
                        resolve(questions.result);
                    },
                    error: function (xhr, status, error) {
                        console.error('Error generating questions:', error);
                        alert('Error generating questions: ' + xhr.responseText);
                        reject(error);
                    }
                });
            });
        }

        function selectQuestionsForAttempt() {
            if (currentAttempt <= 3) {
                return selectNewQuestionsWithMaxRepeat();
            } else {
                return selectQuestionsFromFullPool();
            }
        }

        function selectNewQuestionsWithMaxRepeat() {
            const selectedQuestions = [];
            const availableQuestions = [...questionPool];

            availableQuestions.sort((a, b) => a.timesUsed - b.timesUsed);

            const newQuestionsCount = Math.min(4, availableQuestions.filter(q => q.timesUsed === 0).length);
            for (let i = 0; i < newQuestionsCount; i++) {
                const question = availableQuestions.find(q => q.timesUsed === 0);
                if (question) {
                    selectedQuestions.push({ ...question });
                    question.timesUsed++;
                    availableQuestions.splice(availableQuestions.indexOf(question), 1);
                }
            }

            while (selectedQuestions.length < questionsPerAttempt && availableQuestions.length > 0) {
                const question = availableQuestions[0];
                selectedQuestions.push({ ...question });
                question.timesUsed++;
                availableQuestions.splice(0, 1);
            }

            return selectedQuestions.sort(() => 0.5 - Math.random());
        }

        function selectQuestionsFromFullPool() {
            const shuffledPool = [...questionPool].sort(() => 0.5 - Math.random());
            return shuffledPool.slice(0, questionsPerAttempt).map(q => {
                q.timesUsed++;
                return { ...q };
            });
        }

        async function startQuiz() {
            if (questionPool.length === 0) {
                const success = await initializeQuestionPool();
                if (!success) return;
            }

            currentAttempt++;
            currentQuestions = selectQuestionsForAttempt();
            renderQuestions();
            switchToTab('quiz');
        }

        function renderQuestions() {
            debugger;
            questionsContainer.empty();

            currentQuestions.forEach((question, index) => {
                const instanceId = `${question.Id}-${Date.now()}`;

                const questionHtml = `
                    <div class="question-container" data-question-id="${instanceId}">
                        <h5>Question ${index + 1}: ${question.Text}</h5>
                        ${question.Options.map(option => `
                            <div class="form-check">
                                <input class="form-check-input option-input" type="radio"
                                       name="question-${instanceId}"
                                       id="${option.Id}"
                                       value="${option.Text}">
                                <label class="form-check-label option-label" for="${option.Id}">
                                    ${option.Text}
                                </label>
                            </div>
                        `).join('')}
                        <input type="hidden" class="correct-answer" value="${question.Options.find(o => o.IsCorrect)?.Text || ''}">
                        <input type="hidden" class="explanation" value="${question.Explanation}">
                        <input type="hidden" class="document-reference" value="${question.DocumentReference}">
                    </div>
                `;

                questionsContainer.append(questionHtml);
            });
        }

        function submitQuiz(e) {
            debugger
            e.preventDefault();

            const results = calculateResults();
            const attemptRecord = {
                attemptNumber: currentAttempt,
                date: new Date(),
                questions: currentQuestions,
                score: results.score,
                passed: results.score >= passingPercentage,
                details: results.details
            };
            debugger
            attemptHistory.push(attemptRecord);
            displayResults(results);
            switchToTab('results');
        }

        function calculateResults() {
            const questionContainers = $('.question-container');
            let correctCount = 0;
            const details = [];

            questionContainers.each(function () {
                const container = $(this);
                const questionId = container.attr('data-question-id');
                const selectedOption = container.find('input[type="radio"]:checked');
                const correctAnswerId = container.find('.correct-answer').val();
                const explanation = container.find('.explanation').val();
                const documentReference = container.find('.document-reference').val();

                const isCorrect = selectedOption.length && selectedOption.val() === correctAnswerId;
                if (isCorrect) correctCount++;

                details.push({
                    questionId,
                    questionText: currentQuestions.find(q => `${q.id}-${Date.now()}` === questionId)?.text || '',
                    selectedOption: selectedOption.length ? selectedOption.val() : '',
                    correctAnswer: correctAnswerId,
                    isCorrect,
                    explanation,
                    documentReference
                });
            });

            const score = Math.round((correctCount / questionContainers.length) * 100);
            const passed = score >= passingPercentage;

            return {
                score,
                passed,
                correctCount,
                totalQuestions: questionContainers.length,
                details
            };
        }

        function displayResults(results) {
            retakeQuizBtn.show();

            resultsDetails.html(`
                <div class="alert ${results.passed ? 'alert-success' : 'alert-danger'}">
                    <h5>You scored ${results.score}% (${results.correctCount}/${results.totalQuestions} correct)</h5>
                    <p>${results.passed ? 'Congratulations! You passed the quiz.' : `You need ${passingPercentage}% to pass.`}</p>
                    <p>You can retake the quiz to improve your score.</p>
                </div>

                <h5 class="mt-4">Question Review:</h5>
                ${results.details.map(detail => `
                    <div class="card mb-3 ${detail.isCorrect ? 'border-success' : 'border-danger'}">
                        <div class="card-body">
                            <h6 class="card-title">${detail.questionText}</h6>
                            <p class="card-text">
                                <strong>Your answer:</strong> ${getOptionText(detail.questionId, detail.selectedOption)}<br>
                                <strong>Correct answer:</strong> ${getOptionText(detail.questionId, detail.correctAnswer)}<br>
                                <strong>Explanation:</strong> ${detail.explanation}
                            </p>
                        </div>
                    </div>
                `).join('')}
            `);

            renderResultsChart(results);
        }

        function renderAttemptLog() {
            debugger
            if (attemptHistory.length === 0) {
                attemptLog.html('<p>No quiz attempts recorded yet.</p>');
                return;
            }

            attemptLog.html(attemptHistory.map(attempt => `
                <div class="attempt-item ${attempt.attemptNumber === currentAttempt ? 'highlight-current' : ''}">
                    <div class="d-flex justify-content-between">
                        <span><strong>Attempt #${attempt.attemptNumber}</strong></span>
                        <span class="${attempt.passed ? 'text-success' : 'text-danger'}">
                            ${attempt.score}% - ${attempt.passed ? 'Passed' : 'Failed'}
                        </span>
                    </div>
                    <div class="attempt-date text-muted">
                        ${formatDate(attempt.date)}
                    </div>
                </div>
            `).join(''));
        }

        function formatDate(date) {
            return new Date(date).toLocaleString('en-US', {
                year: 'numeric',
                month: 'short',
                day: 'numeric',
                hour: '2-digit',
                minute: '2-digit'
            });
        }

        function getOptionText(questionId, optionId) {
            if (!optionId) return "No answer selected";

            const baseQuestionId = questionId.split('-').slice(0, -1).join('-');
            const question = currentQuestions.find(q => q.id === baseQuestionId);

            if (!question) return optionId;
            const option = question.options.find(o => o.id === optionId);
            return option ? option.text : optionId;
        }

        function renderResultsChart(results) {
            const ctx = document.getElementById('resultsChart').getContext('2d');

            if (resultsChart) {
                resultsChart.destroy();
            }

            resultsChart = new Chart(ctx, {
                type: 'doughnut',
                data: {
                    labels: ['Correct', 'Incorrect'],
                    datasets: [{
                        data: [results.correctCount, results.totalQuestions - results.correctCount],
                        backgroundColor: ['#4CAF50', '#F44336'],
                        borderWidth: 1
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'bottom'
                        },
                        tooltip: {
                            callbacks: {
                                label: function (context) {
                                    const label = context.label || '';
                                    const value = context.raw || 0;
                                    const percentage = Math.round((value / results.totalQuestions) * 100);
                                    return `${label}: ${value} (${percentage}%)`;
                                }
                            }
                        }
                    }
                }
            });
        }

        function retakeQuiz() {
            startQuiz();
        }

        function switchToTab(tabName) {
            debugger
            let container = $("#SkillSetQuizTab");

            // Hide all tab contents within the container
            container.find('.tab-pane').removeClass('show active');

            // Deactivate all tabs within the container
            container.find('.nav-link').removeClass('active');

            // Activate the selected tab within the container
            container.find(`.nav-link[href="#${tabName}"]`).addClass('active');

            // Show the selected tab content within the container
            container.find(`#${tabName}`).addClass('show active');

            if (tabName === 'history') {
                renderAttemptLog();
            }
        }

        // function switchToTab(tabName) {
        //     // Hide all tab contents
        //     $('.tab-pane').removeClass('show active');

        //     // Deactivate all tabs
        //     $('.nav-link').removeClass('active');

        //     // Activate the selected tab
        //     $(`.nav-link[href="#${tabName}"]`).addClass('active');

        //     // Show the selected tab content
        //     $(`#${tabName}`).addClass('show active');

        //     if (tabName === 'history') {
        //         renderAttemptLog();
        //     }
        // }

       
        
    };
})(jQuery);