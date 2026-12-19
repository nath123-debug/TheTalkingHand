# The Talking Hand: Real-Time Sign-to-Speech Translation via On-Device Computer Vision

A web-based sign language translation prototype built with **HTML, CSS, and JavaScript**, **MediaPipe** hand landmark detection, a **browser-compatible gesture classification model**, and the **Web Speech API** for spoken output. It recognizes selected Filipino Sign Language (FSL) gestures through the device camera and converts them into text and speech, with the camera frames processed on the device.

> Reference guide: every user, admin function, screen, module, data field, error state, and test area of the prototype is documented below.

> **Document status (December 2026):** reconciled with the project manuscript (Chapters I to III) and the storyboard. Items marked *(proposed)* are design decisions that the manuscript leaves open or that are still to be finalized during prototype development. Where this guide and the code disagree, the code wins. See §14 for open items.

Base URL (development): `http://localhost:5500` *(proposed; replace with your local server address)*

---

## 1. System Overview

The Talking Hand centralizes:

- Live camera access through the browser, with permission requested from the user
- Hand detection and landmark extraction from video frames
- Gesture classification into a limited set of supported FSL gestures
- Gesture-to-text translation, shown on screen as the recognized text
- Text-to-speech output on demand through the browser
- Clear status and error messages (camera blocked, no hand detected, gesture not recognized)
- A supported gestures list and a short how-to guide
- Anonymous user feedback on recognition quality
- An admin panel for the gesture vocabulary, the recognition model, user feedback, and system errors

The system does **not** require users to create an account. Only admins sign in.

## 2. Users and Roles

| Role | Sign-in | What they can do |
|---|---|---|
| **User** | None | Allow camera access, start and stop recognition, perform a supported gesture, read the recognized text, play speech, view supported gestures and instructions, send feedback |
| **Admin** | Email and password | Everything in the admin panel: manage the gesture vocabulary, update and publish the recognition model, review user feedback, monitor system errors, change password, log out |

## 3. Technology Stack

| Layer | Technology | Purpose |
|---|---|---|
| Presentation | HTML, CSS, JavaScript | Builds the pages, controls, and user interaction |
| Camera and vision | Browser MediaDevices API, MediaPipe, optional OpenCV.js | Accesses the camera and detects hand landmarks |
| Recognition | Browser-compatible gesture classification model | Classifies hand landmarks into supported gesture labels |
| Output | JavaScript, Web Speech API (`speechSynthesis`) | Displays recognized text and speaks it aloud |
| Data *(if needed)* | Database selected during implementation | Stores gesture definitions, feedback, and admin records |

## 4. Modules

| Module | Description |
|---|---|
| User Interface Module | Displays the web app, instructions, camera preview, controls, and results |
| Camera Access Module | Requests permission and obtains the live camera stream |
| Hand Detection Module | Detects the hand and extracts landmark information from video frames |
| Gesture Recognition Module | Classifies detected hand information into supported gesture categories |
| Text Translation Module | Maps the recognized gesture label to its text |
| Text-to-Speech Module | Converts the displayed text into spoken output when activated |
| Error and Status Module | Shows messages for permission issues, missing hand detection, and unrecognized gestures |
| Admin Module *(added with the admin panel)* | Gesture vocabulary, model versions, feedback review, error monitoring, admin account |

## 5. Screens and URLs

### 5.1 User screens

| Screen | URL *(proposed)* | Purpose |
|---|---|---|
| Home | `/` | Introduction, **Start translating**, **Supported gestures**, **How it works** |
| Camera permission | `/translate` | Browser prompt: **Allow** or **Block** |
| Translate (ready) | `/translate` | Camera preview, **Start recognition**, **Play speech**, **Need help?** |
| Translate (recognizing) | `/translate` | Hand landmarks, recognized text, match percentage, **Play speech**, **Stop**, **Feedback** |
| Gesture not recognized | `/translate` | Error message, **Try again**, **Supported gestures** |
| Camera blocked | `/translate` | Steps to re-enable the camera, **Reload page** |
| Supported gestures | `/gestures` | Searchable list of supported gestures |
| How to use | `/help` | Four-step guide |
| Send feedback | `/feedback` | Rating, gesture, comment |
| Feedback sent | `/feedback/thanks` | Confirmation |

### 5.2 Admin screens

| Screen | URL *(proposed)* | Purpose |
|---|---|---|
| Admin sign in | `/admin/login` | Email and password |
| Dashboard | `/admin` | Sessions, accuracy, gesture count, new feedback, recognitions per day |
| Manage gesture vocabulary | `/admin/gestures` | List, **Add gesture**, **Edit**, **Remove** |
| Add or edit gesture | `/admin/gestures/new` | Name, output text, sample capture, **Save gesture** |
| Recognition model | `/admin/model` | Live version, upload a candidate, **Run test**, **Publish version** |
| User feedback | `/admin/feedback` | Ratings and comments, mark as reviewed |
| System errors | `/admin/errors` | Error log with counts and last seen, filter by type |
| Account | `/admin/account` | Change password, **Log out** |

## 6. Recognition Workflow

1. The user opens the app and taps **Start translating**.
2. The browser asks for camera permission. If blocked, the **Camera blocked** screen is shown.
3. The camera preview opens and the user taps **Start recognition**.
4. Each video frame goes to the hand detection module, which returns hand landmarks.
5. The landmarks are classified into a supported gesture label with a confidence score.
6. If the label is a match, the recognized text is shown. If not, the **Gesture not recognized** message is shown.
7. The user taps **Play speech** to hear the text through the Web Speech API.
8. The user taps **Stop** or sends **Feedback**.

All processing in steps 4 to 5 runs on the device.

## 7. Data Model

Based on the data dictionary in the manuscript. Admin-related tables are *(proposed)* additions.

**Gesture**

| Field | Type *(proposed)* | Description |
|---|---|---|
| `gesture_id` | Integer | Unique identifier |
| `gesture_name` | Varchar | Name or label of the gesture |
| `text_output` | Varchar/Text | Text shown when the gesture is recognized |
| `description` | Text | Short explanation |
| `model_label` | Varchar | Class label used by the recognition model |
| `is_active` | Boolean | Whether the gesture is currently supported |

**Feedback**

| Field | Type *(proposed)* | Description |
|---|---|---|
| `feedback_id` | Integer | Unique identifier |
| `gesture_id` | Integer | Related gesture |
| `rating` | Integer | 1 to 5 |
| `comment` | Text | Optional suggestion |
| `status` | Varchar | New or Reviewed |

**Admin, ModelVersion, ErrorLog** *(proposed)*

| Table | Fields |
|---|---|
| `AdminAccount` | `admin_id`, `email`, `password_hash` |
| `ModelVersion` | `version_id`, `version_label`, `test_accuracy`, `is_published`, `uploaded_at` |
| `ErrorLog` | `error_id`, `error_type`, `count`, `last_seen` |

## 8. Supported Gestures

The recognition vocabulary is limited to the gestures selected and prepared for the project. The list below is a **sample** and is to be replaced with the final gesture set.

| Gesture | Output text |
|---|---|
| Hello | Hello |
| Thank you | Thank you |
| Yes | Yes |
| No | No |
| Please | Please |
| Help | I need help |

## 9. Error and Status States

| Situation | What the user sees |
|---|---|
| Camera permission denied | **Camera access is blocked** with steps and **Reload page** |
| No camera found | Message that no camera was detected |
| No hand detected | Prompt to place the hand inside the frame |
| Gesture not recognized | **Gesture not recognized** with **Try again** |
| Speech not supported | Text still shown; speech button explains it is unavailable |

## 10. Getting Started *(proposed)*

Requirements: a current browser with camera access, and a device with a working camera and speaker.

```bash
# clone the repository
git clone <your-repository-url>
cd the-talking-hand

# serve the folder with any static server, for example:
npx serve . -l 5500
```

Then open `http://localhost:5500` and allow camera access. Camera access works on `localhost` and on HTTPS pages only.

## 11. Requirements

| Item | Minimum / recommended |
|---|---|
| Operating system | Windows, macOS, or a supported mobile OS |
| Browser | Current browser supporting camera access, MediaPipe, and the Web Speech API |
| Camera | Built-in or external webcam with a clear view of the hand |
| Environment | Even lighting and a plain background improve accuracy |

## 12. Testing and Evaluation

| Area | What is checked |
|---|---|
| Functionality | Camera access, hand detection, recognition, text output, speech output |
| Accuracy | Correct gesture recognized under normal conditions |
| Response time | Time from gesture to displayed text |
| Usability | Ease of use as rated by respondents |
| Error handling | Blocked camera, no hand, unrecognized gesture, unsupported speech |
| Admin panel | Gesture add, edit, remove; model publish; feedback review; password change |

## 13. Limitations

- Only the selected set of FSL gestures is recognized, not full sign language.
- Accuracy depends on lighting, camera quality, hand position, movement, background, and individual differences in signing.
- Speech output depends on browser support for the Web Speech API.
- The prototype is an academic project and is not a replacement for a human interpreter.





