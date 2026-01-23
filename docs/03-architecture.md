# Architecture

## Component Overview

This document describes the conceptual architecture of the interactive portfolio system. Implementation technology choices are intentionally omitted.

## Component Diagram

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              Browser Client                                  │
│  ┌─────────────────────────────────┐  ┌──────────────────────────────────┐  │
│  │       Chat Interface            │  │        Demo Panel                │  │
│  │  ┌───────────────────────────┐  │  │  ┌────────────────────────────┐  │  │
│  │  │ Message Display           │  │  │  │ Project List / Demo View   │  │  │
│  │  │ Input Field               │  │  │  │ Interaction Capture        │  │  │
│  │  │ Context Indicator         │  │  │  │ Navigation Handler         │  │  │
│  │  └───────────────────────────┘  │  │  └────────────────────────────┘  │  │
│  └──────────────┬──────────────────┘  └───────────────┬──────────────────┘  │
│                 │                                     │                      │
│                 │         ┌───────────────────┐       │                      │
│                 │         │  Demo Controller  │◄──────┘                      │
│                 │         │  (Client-side)    │                              │
│                 │         └─────────┬─────────┘                              │
│                 │                   │                                        │
└─────────────────┼───────────────────┼────────────────────────────────────────┘
                  │                   │
                  ▼                   ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                              Backend Server                                  │
│                                                                              │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                         LLM Middleware                               │    │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────────────┐  │    │
│  │  │ Message Handler │  │ Tool Executor   │  │ Context Manager     │  │    │
│  │  │                 │  │                 │  │ (Token Tracking)    │  │    │
│  │  └─────────────────┘  └─────────────────┘  └─────────────────────┘  │    │
│  └──────────────┬────────────────┬───────────────────┬──────────────────┘    │
│                 │                │                   │                       │
│                 ▼                ▼                   ▼                       │
│  ┌──────────────────┐  ┌─────────────────┐  ┌───────────────────────┐       │
│  │  LLM Provider    │  │ Document Store  │  │   Demo State Store    │       │
│  │  (External API)  │  │                 │  │                       │       │
│  └──────────────────┘  └─────────────────┘  └───────────────────────┘       │
│                                                                              │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                         Admin Module                                 │    │
│  │  ┌─────────────┐  ┌──────────────┐  ┌──────────────┐  ┌──────────┐  │    │
│  │  │ Auth        │  │ Project CRUD │  │ Slug Manager │  │ Config   │  │    │
│  │  └─────────────┘  └──────────────┘  └──────────────┘  └──────────┘  │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
│                                                                              │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                         Data Layer                                   │    │
│  │  ┌─────────────┐  ┌──────────────┐  ┌──────────────────────────┐   │    │
│  │  │ Database    │  │ File Storage │  │ Session Store            │   │    │
│  │  └─────────────┘  └──────────────┘  └──────────────────────────┘   │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
│                                                                              │
└─────────────────────────────────────────────────────────────────────────────┘
```

## Data Flow Sequences

### Sequence 1: User Sends Chat Message

```
┌────────┐     ┌──────────────┐     ┌────────────────┐     ┌──────────────┐
│ User   │     │ Chat         │     │ LLM Middleware │     │ LLM Provider │
│        │     │ Interface    │     │                │     │              │
└───┬────┘     └──────┬───────┘     └───────┬────────┘     └──────┬───────┘
    │                 │                     │                     │
    │ Type message    │                     │                     │
    │────────────────>│                     │                     │
    │                 │                     │                     │
    │                 │ Send message +      │                     │
    │                 │ demo context        │                     │
    │                 │────────────────────>│                     │
    │                 │                     │                     │
    │                 │                     │ Check token count   │
    │                 │                     │ (shrink if needed)  │
    │                 │                     │                     │
    │                 │                     │ Forward to LLM      │
    │                 │                     │────────────────────>│
    │                 │                     │                     │
    │                 │                     │ Stream response     │
    │                 │                     │<────────────────────│
    │                 │                     │                     │
    │                 │ Stream tokens       │                     │
    │                 │<────────────────────│                     │
    │                 │                     │                     │
    │ Display message │                     │                     │
    │<────────────────│                     │                     │
    │                 │                     │                     │
```

### Sequence 2: User Interacts with Demo

```
┌────────┐     ┌──────────────┐     ┌─────────────────┐     ┌────────────────┐
│ User   │     │ Demo Panel   │     │ Demo Controller │     │ LLM Middleware │
│        │     │              │     │                 │     │                │
└───┬────┘     └──────┬───────┘     └────────┬────────┘     └───────┬────────┘
    │                 │                      │                      │
    │ Click element   │                      │                      │
    │────────────────>│                      │                      │
    │                 │                      │                      │
    │                 │ Capture event        │                      │
    │                 │─────────────────────>│                      │
    │                 │                      │                      │
    │                 │                      │ Format as context    │
    │                 │                      │ [USER_ACTION]...     │
    │                 │                      │─────────────────────>│
    │                 │                      │                      │
    │                 │                      │                      │ Store in
    │                 │                      │                      │ context
    │                 │                      │                      │
    │                 │ Execute navigation   │                      │
    │                 │ (if applicable)      │                      │
    │                 │<─────────────────────│                      │
    │                 │                      │                      │
    │ See updated     │                      │                      │
    │ demo state      │                      │                      │
    │<────────────────│                      │                      │
    │                 │                      │                      │
```

### Sequence 3: LLM Requests Demo Navigation

```
┌──────────────┐     ┌────────────────┐     ┌─────────────────┐     ┌──────────────┐
│ LLM Provider │     │ LLM Middleware │     │ Demo Controller │     │ Demo Panel   │
│              │     │                │     │                 │     │              │
└──────┬───────┘     └───────┬────────┘     └────────┬────────┘     └──────┬───────┘
       │                     │                       │                     │
       │ Tool call:          │                       │                     │
       │ navigate_demo()     │                       │                     │
       │────────────────────>│                       │                     │
       │                     │                       │                     │
       │                     │ Parse tool call       │                     │
       │                     │                       │                     │
       │                     │ Request navigation    │                     │
       │                     │──────────────────────>│                     │
       │                     │                       │                     │
       │                     │                       │ Show pulsating      │
       │                     │                       │ indicator           │
       │                     │                       │────────────────────>│
       │                     │                       │                     │
       │                     │                       │ Wait 1 second       │
       │                     │                       │                     │
       │                     │                       │ Execute navigation  │
       │                     │                       │────────────────────>│
       │                     │                       │                     │
       │                     │                       │ Return new state    │
       │                     │                       │<────────────────────│
       │                     │                       │                     │
       │                     │ Tool result           │                     │
       │                     │<──────────────────────│                     │
       │                     │                       │                     │
       │ Continue response   │                       │                     │
       │<────────────────────│                       │                     │
       │                     │                       │                     │
```

### Sequence 4: LLM Queries Documentation

```
┌──────────────┐     ┌────────────────┐     ┌────────────────┐
│ LLM Provider │     │ LLM Middleware │     │ Document Store │
│              │     │                │     │                │
└──────┬───────┘     └───────┬────────┘     └───────┬────────┘
       │                     │                      │
       │ Tool call:          │                      │
       │ query_project_docs()│                      │
       │────────────────────>│                      │
       │                     │                      │
       │                     │ Search documents     │
       │                     │─────────────────────>│
       │                     │                      │
       │                     │                      │ Find relevant
       │                     │                      │ excerpts
       │                     │                      │
       │                     │ Return excerpts      │
       │                     │<─────────────────────│
       │                     │                      │
       │ Tool result with    │                      │
       │ document content    │                      │
       │<────────────────────│                      │
       │                     │                      │
       │ Use info in         │                      │
       │ response            │                      │
       │                     │                      │
```

## Tool/Function Calling Layer

The LLM Middleware implements a tool layer that bridges the LLM's capabilities with system functions:

```
┌─────────────────────────────────────────────────────────────────────────┐
│                        Tool/Function Layer                               │
│                                                                          │
│  ┌─────────────────────────────────────────────────────────────────┐    │
│  │                      Tool Registry                               │    │
│  │  ┌───────────────┐  ┌───────────────┐  ┌───────────────┐        │    │
│  │  │ navigate_demo │  │ get_demo_state│  │ list_projects │        │    │
│  │  └───────────────┘  └───────────────┘  └───────────────┘        │    │
│  │  ┌───────────────┐  ┌───────────────┐  ┌───────────────┐        │    │
│  │  │ select_project│  │query_proj_docs│  │query_demo_docs│        │    │
│  │  └───────────────┘  └───────────────┘  └───────────────┘        │    │
│  └─────────────────────────────────────────────────────────────────┘    │
│                                    │                                     │
│                                    ▼                                     │
│  ┌─────────────────────────────────────────────────────────────────┐    │
│  │                      Tool Executor                               │    │
│  │  - Validates tool calls from LLM                                 │    │
│  │  - Routes to appropriate handler                                 │    │
│  │  - Formats results for LLM consumption                           │    │
│  │  - Handles errors gracefully                                     │    │
│  └─────────────────────────────────────────────────────────────────┘    │
│                                                                          │
└─────────────────────────────────────────────────────────────────────────┘
```

### Tool Call Flow

1. LLM generates a tool call in its response
2. Middleware intercepts and parses the tool call
3. Tool Executor validates parameters
4. Appropriate handler executes the tool
5. Result formatted and returned to LLM
6. LLM incorporates result into ongoing response

### Error Handling

- Invalid tool calls return structured error messages
- Failed operations return failure status with reason
- LLM can retry or inform user based on error type
